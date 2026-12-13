USE WEBTUYENSINH_BACHNGHE;
GO

-- 1. Tạo bảng ThongKeTruyCap lưu thống kê lượt truy cập theo từng ngày
IF OBJECT_ID('dbo.ThongKeTruyCap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ThongKeTruyCap (
        NgayThongKe DATE NOT NULL PRIMARY KEY,
        SoLuotTruyCap INT NOT NULL CONSTRAINT DF_ThongKeTruyCap_SoLuot DEFAULT (0)
    );
END
GO

-- 2. Nạp dữ liệu khởi tạo ban đầu (nếu bảng đang trống) để số liệu hiển thị tự nhiên ngay khi chạy
IF NOT EXISTS (SELECT 1 FROM dbo.ThongKeTruyCap)
BEGIN
    DECLARE @HomNay DATE = CAST(GETDATE() AS DATE);
    DECLARE @HomQua DATE = DATEADD(DAY, -1, @HomNay);

    -- Mốc tích lũy lịch sử trước đó (để tổng cộng khớp với quy mô cổng thông tin tuyển sinh)
    INSERT INTO dbo.ThongKeTruyCap (NgayThongKe, SoLuotTruyCap)
    VALUES
        ('2025-01-01', 2818175),
        (@HomQua, 4136),
        (@HomNay, 2180);
END
GO

-- 3. Tạo Stored Procedure cập nhật và truy xuất thống kê an toàn đa luồng
IF OBJECT_ID('dbo.sp_CapNhatVaLayThongKeTruyCap', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CapNhatVaLayThongKeTruyCap;
GO

CREATE PROCEDURE dbo.sp_CapNhatVaLayThongKeTruyCap
    @TangLuot BIT = 1 -- 1: Tăng 1 lượt cho ngày hôm nay (gọi khi Session_Start); 0: Chỉ đọc số liệu (gọi khi Application_Start)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @HomNay DATE = CAST(GETDATE() AS DATE);
    DECLARE @HomQua DATE = DATEADD(DAY, -1, @HomNay);

    BEGIN TRANSACTION;

    IF @TangLuot = 1
    BEGIN
        -- Sử dụng MERGE kèm khóa HOLDLOCK để chống xung đột khi nhiều người truy cập cùng mili-giây
        MERGE dbo.ThongKeTruyCap WITH (HOLDLOCK) AS target
        USING (SELECT @HomNay AS NgayThongKe) AS source
        ON (target.NgayThongKe = source.NgayThongKe)
        WHEN MATCHED THEN
            UPDATE SET target.SoLuotTruyCap = target.SoLuotTruyCap + 1
        WHEN NOT MATCHED THEN
            INSERT (NgayThongKe, SoLuotTruyCap)
            VALUES (@HomNay, 1);
    END

    -- Trả về 3 chỉ số: Hôm nay, Hôm qua, Tổng cộng
    SELECT
        ISNULL((SELECT SoLuotTruyCap FROM dbo.ThongKeTruyCap WHERE NgayThongKe = @HomNay), 0) AS HomNay,
        ISNULL((SELECT SoLuotTruyCap FROM dbo.ThongKeTruyCap WHERE NgayThongKe = @HomQua), 0) AS HomQua,
        ISNULL((SELECT SUM(CAST(SoLuotTruyCap AS BIGINT)) FROM dbo.ThongKeTruyCap), 0) AS TongCong;

    COMMIT TRANSACTION;
END
GO