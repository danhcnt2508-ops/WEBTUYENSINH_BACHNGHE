-- Trigger bảo vệ nghiệp vụ cấp CSDL: Chặn nộp hồ sơ đợt mới khi đã có hồ sơ ở đợt khác
IF OBJECT_ID('trg_ChongNopTrungHoSoTheoDot', 'TR') IS NOT NULL
    DROP TRIGGER trg_ChongNopTrungHoSoTheoDot;
GO

CREATE TRIGGER trg_ChongNopTrungHoSoTheoDot
ON HoSoTuyenSinh
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaHoSoCu NVARCHAR(50);
    DECLARE @TenDotCu NVARCHAR(200);
    DECLARE @TenTrangThaiCu NVARCHAR(100);

    -- Kiểm tra xem ThiSinhID vừa chèn đã có hồ sơ nào khác đang tồn tại (khác trạng thái Từ chối/Hủy) chưa
    SELECT TOP 1
        @MaHoSoCu = hsCu.MaHoSo,
        @TenDotCu = dts.TenDot,
        @TenTrangThaiCu = tths.TenTrangThai
    FROM inserted i
    INNER JOIN HoSoTuyenSinh hsCu ON i.ThiSinhID = hsCu.ThiSinhID AND i.HoSoID <> hsCu.HoSoID
    INNER JOIN DotTuyenSinh dts ON hsCu.DotTuyenSinhID = dts.DotTuyenSinhID
    INNER JOIN TrangThaiHoSo tths ON hsCu.TrangThaiHoSoID = tths.TrangThaiHoSoID
    WHERE tths.TenTrangThai NOT IN (N'Từ chối', N'Hủy');

    IF @MaHoSoCu IS NOT NULL
    BEGIN
        DECLARE @ErrorMsg NVARCHAR(500) = N'Vi phạm quy chế tuyển sinh: Thí sinh đã nộp hồ sơ mã [' + @MaHoSoCu 
            + N'] tại [' + @TenDotCu + N'] (Trạng thái: ' + @TenTrangThaiCu 
            + N'). Không thể nộp thêm hồ sơ ở đợt tuyển sinh khác.';
        RAISERROR(@ErrorMsg, 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO