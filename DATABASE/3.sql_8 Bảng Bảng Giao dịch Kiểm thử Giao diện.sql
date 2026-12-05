--1. Bảng ThiSinh: Lưu trữ thông tin cá nhân của thí sinh, bao gồm họ tên, ngày sinh, giới tính, số CCCD, dân tộc, số điện thoại, địa chỉ thường trú và tạm trú, cũng như ảnh thẻ.
INSERT INTO ThiSinh (
    HoTen, NgaySinh, GioiTinh, SoCCCD, DanToc, SoDienThoai, 
    DiaChiThuongTruXa, DiaChiThuongTruTinh, DiaChiTamTruXa, DiaChiTamTruTinh, AnhThe
)
VALUES
    -- Nhóm thí sinh tốt nghiệp THPT (Xét tuyển Cao đẳng)
    (N'Trần Minh Quân',     '2008-05-14', N'Nam', '079208001234', N'Kinh',  '0909123456', N'Xã Phước Vĩnh An',  N'TP. Hồ Chí Minh', NULL, NULL, '/Content/Images/ThiSinh/ts_01.jpg'),
    (N'Võ Thị Kim Oanh',    '2008-09-22', N'Nữ',  '072308005678', N'Kinh',  '0918234567', N'Phường Trảng Bàng', N'Tây Ninh',        N'Xã Tân An Hội',   N'TP. Hồ Chí Minh', '/Content/Images/ThiSinh/ts_02.jpg'),
    (N'Lê Hoàng Phúc',      '2007-11-03', N'Nam', '080207009101', N'Kinh',  '0937345678', N'Xã Đức Hòa Hạ',     N'Long An',         N'Phường Tân Định', N'TP. Hồ Chí Minh', '/Content/Images/ThiSinh/ts_03.jpg'),
    (N'Châu Ngọc Bích',     '2008-02-19', N'Nữ',  '079308001122', N'Hoa',   '0988456789', N'Phường 11',         N'TP. Hồ Chí Minh', NULL, NULL, '/Content/Images/ThiSinh/ts_04.jpg'),

    -- Nhóm thí sinh tốt nghiệp THCS (Xét tuyển Trung cấp 9+)
    (N'Nguyễn Gia Huy',     '2011-07-08', N'Nam', '079211003344', N'Kinh',  '0903567890', N'Xã Hóc Môn',        N'TP. Hồ Chí Minh', NULL, NULL, '/Content/Images/ThiSinh/ts_05.jpg'),
    (N'Phạm Thảo Vy',       '2011-03-25', N'Nữ',  '074311005566', N'Kinh',  '0919678901', N'Phường Dĩ An',      N'Bình Dương',      N'Phường An Nhơn',  N'TP. Hồ Chí Minh', '/Content/Images/ThiSinh/ts_06.jpg'),
    (N'Thạch Hoàng Kha',    '2010-12-12', N'Nam', '084210007788', N'Khmer', '0977789012', N'Xã Mỹ Cẩm',         N'Trà Vinh',        N'Xã Hóc Môn',      N'TP. Hồ Chí Minh', '/Content/Images/ThiSinh/ts_07.jpg'),
    (N'Đặng Mai Phương',    '2011-08-30', N'Nữ',  '079311009900', N'Kinh',  '0938890123', N'Phường Thới An',    N'TP. Hồ Chí Minh', NULL, NULL, '/Content/Images/ThiSinh/ts_08.jpg');
GO

--2. Bảng TaiKhoaN: Lưu trữ thông tin thí sinh đăng nhập vào hệ thống, bao gồm tên đăng nhập, mật khẩu hash, loại tài khoản, liên kết với thí sinh và vai trò.
-- 2.1. Truy vấn tự động VaiTroID của nhóm ThiSinh
DECLARE @Role_ThiSinh INT = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'ThiSinh');

-- 2.2. Chèn đồng loạt 8 tài khoản cho 8 thí sinh đã nạp trong bảng ThiSinh
-- Quy ước theo Từ điển dữ liệu: TenDangNhap của thí sinh chính là SoCCCD
-- Chuỗi MatKhauHash bên dưới là mã băm SHA-256 của mật khẩu mặc định: "ThiSinh@2026"
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, LoaiTaiKhoan, CanBoID, ThiSinhID, VaiTroID, TrangThaiKhoa)
SELECT 
    ts.SoCCCD AS TenDangNhap,
    '5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8' AS MatKhauHash,
    N'ThiSinh' AS LoaiTaiKhoan,
    NULL AS CanBoID,
    ts.ThiSinhID AS ThiSinhID,
    @Role_ThiSinh AS VaiTroID,
    0 AS TrangThaiKhoa
FROM ThiSinh ts
WHERE ts.SoCCCD IN (
    '079208001234', '072308005678', '080207009101', '079308001122',
    '079211003344', '074311005566', '084210007788', '079311009900'
)
AND NOT EXISTS (
    SELECT 1 FROM TaiKhoan tk WHERE tk.TenDangNhap = ts.SoCCCD
);
GO

/*4 bảng hồ sơ tuyển sinh (HoSoTuyenSinh, NguyenVongDangKy 1–3 NV, BangCapDiemSo, LePhiTuyenSinh) 
bao quát đầy đủ các trạng thái (Mới đăng ký, Chờ duyệt, Cần bổ sung, Đã duyệt, Trúng tuyển, Từ chối)*/
GO
-- ============================================================================
-- BƯỚC 0: KHAI BÁO BIẾN TRA CỨU KHÓA NGOẠI ĐỘNG (ĐẢM BẢO KHÔNG LỆCH ID)
-- ============================================================================
DECLARE @Dot2026_Mo INT   = (SELECT TOP 1 DotTuyenSinhID FROM DotTuyenSinh WHERE TrangThai = N'Đang mở' ORDER BY DotTuyenSinhID DESC);
DECLARE @Dot2026_Dong INT = (SELECT TOP 1 DotTuyenSinhID FROM DotTuyenSinh WHERE NamHoc = 2026 AND TrangThai = N'Đã đóng' ORDER BY DotTuyenSinhID DESC);
DECLARE @CBDuyetID INT    = (SELECT CanBoID FROM CanBo WHERE MaCanBo = 'CB002'); -- Trần Thị Lan Anh (Cán bộ Duyệt)

-- Trạng thái hồ sơ
DECLARE @TT_Moi INT       = (SELECT TrangThaiHoSoID FROM TrangThaiHoSo WHERE TenTrangThai = N'Mới đăng ký');
DECLARE @TT_ChoDuyet INT  = (SELECT TrangThaiHoSoID FROM TrangThaiHoSo WHERE TenTrangThai = N'Chờ duyệt');
DECLARE @TT_BoSung INT    = (SELECT TrangThaiHoSoID FROM TrangThaiHoSo WHERE TenTrangThai = N'Cần bổ sung');
DECLARE @TT_DaDuyet INT   = (SELECT TrangThaiHoSoID FROM TrangThaiHoSo WHERE TenTrangThai = N'Đã duyệt');
DECLARE @TT_TrungTuyen INT= (SELECT TrangThaiHoSoID FROM TrangThaiHoSo WHERE TenTrangThai = N'Trúng tuyển');
DECLARE @TT_TuChoi INT    = (SELECT TrangThaiHoSoID FROM TrangThaiHoSo WHERE TenTrangThai = N'Từ chối');

-- 8 Thí sinh mẫu
DECLARE @TS1 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079208001234'); -- Trần Minh Quân (THPT)
DECLARE @TS2 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '072308005678'); -- Võ Thị Kim Oanh (THPT)
DECLARE @TS3 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '080207009101'); -- Lê Hoàng Phúc (THPT)
DECLARE @TS4 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079308001122'); -- Châu Ngọc Bích (THPT)
DECLARE @TS5 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079211003344'); -- Nguyễn Gia Huy (THCS)
DECLARE @TS6 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '074311005566'); -- Phạm Thảo Vy (THCS)
DECLARE @TS7 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '084210007788'); -- Thạch Hoàng Kha (THCS)
DECLARE @TS8 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079311009900'); -- Đặng Mai Phương (THCS)


-- ============================================================================
-- 3. BẢNG HoSoTuyenSinh (8 HỒ SƠ BAO QUÁT ĐỦ 6 TRẠNG THÁI)
-- ============================================================================

INSERT INTO HoSoTuyenSinh (
    MaHoSo, ThiSinhID, DotTuyenSinhID, NgayNopHoSo, KieuNopHoSo, 
    TrangThaiHoSoID, CanBoDuyetID, NgayDuyet, NoiDungPhanHoi, GhiChu
)
VALUES
    -- HS01: Trúng tuyển (Đã hoàn tất xét tuyển đợt 2/2026)
    ('HS20260001', @TS1, @Dot2026_Dong, '2026-08-15 09:20:00', N'Trực tuyến',        @TT_TrungTuyen, @CBDuyetID, '2026-08-20 14:10:00', N'Hồ sơ hợp lệ. Chúc mừng thí sinh trúng tuyển NV1.', N'Đã gửi giấy báo trúng tuyển'),
    -- HS02: Trúng tuyển (Thí sinh ngoại tỉnh, nhập hộ trực tiếp)
    ('HS20260002', @TS2, @Dot2026_Dong, '2026-09-02 10:15:00', N'Nhập hộ trực tiếp', @TT_TrungTuyen, @CBDuyetID, '2026-09-05 16:00:00', N'Hồ sơ đầy đủ, trúng tuyển NV2 ngành Logistics.', N'Cán bộ số hóa CB003 tiếp nhận'),
    -- HS03: Đã duyệt (Đủ điều kiện chờ chạy xét tuyển đợt 3/2026)
    ('HS20260003', @TS3, @Dot2026_Mo,   '2026-11-05 08:45:00', N'Trực tuyến',        @TT_DaDuyet,    @CBDuyetID, '2026-11-07 11:30:00', N'Đã đối soát học bạ và CCCD chính xác.', N'Chờ chốt điểm chuẩn đợt 3'),
    -- HS04: Cần bổ sung (Thiếu ảnh mặt sau CCCD & mờ trang điểm lớp 12)
    ('HS20260004', @TS4, @Dot2026_Mo,   '2026-11-10 15:30:00', N'Trực tuyến',        @TT_BoSung,     @CBDuyetID, '2026-11-12 09:00:00', N'Ảnh chụp học bạ lớp 12 bị mờ góc phải và thiếu ảnh mặt sau CCCD. Vui lòng tải lại.', N'Đã gửi thông báo nhắc thí sinh'),
    -- HS05: Chờ duyệt (Hệ Trung cấp 9+, đã đóng lệ phí)
    ('HS20260005', @TS5, @Dot2026_Mo,   '2026-11-18 14:00:00', N'Trực tuyến',        @TT_ChoDuyet,   NULL,       NULL,                  NULL, N'Thí sinh tốt nghiệp THCS, đã nộp lệ phí'),
    -- HS06: Chờ duyệt (Hệ Trung cấp 9+, nhập hộ trực tiếp)
    ('HS20260006', @TS6, @Dot2026_Mo,   '2026-11-20 10:10:00', N'Nhập hộ trực tiếp', @TT_ChoDuyet,   NULL,       NULL,                  NULL, N'Hồ sơ giấy bản cứng lưu tại quầy số 2'),
    -- HS07: Mới đăng ký (Vừa tạo hồ sơ trên cổng, chưa xác nhận lệ phí)
    ('HS20260007', @TS7, @Dot2026_Mo,   '2026-11-25 19:45:00', N'Trực tuyến',        @TT_Moi,        NULL,       NULL,                  NULL, N'Chờ thí sinh hoàn tất lệ phí'),
    -- HS08: Từ chối (Không đạt ngưỡng đầu vào / sai đối tượng)
    ('HS20260008', @TS8, @Dot2026_Mo,   '2026-11-14 11:20:00', N'Trực tuyến',        @TT_TuChoi,     @CBDuyetID, '2026-11-16 15:40:00', N'Thí sinh đăng ký bậc Cao đẳng nhưng chưa có bằng tốt nghiệp THPT hoặc tương đương.', N'Hướng dẫn chuyển sang hệ Trung cấp 9+');


-- ============================================================================
-- 4. BẢNG NguyenVongDangKy (1-3 NGUYỆN VỌNG CHO MỖI HỒ SƠ)
-- ============================================================================

DECLARE @HS1 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260001');
DECLARE @HS2 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260002');
DECLARE @HS3 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260003');
DECLARE @HS4 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260004');
DECLARE @HS5 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260005');
DECLARE @HS6 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260006');
DECLARE @HS7 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260007');
DECLARE @HS8 INT = (SELECT HoSoID FROM HoSoTuyenSinh WHERE MaHoSo = 'HS20260008');

-- Mã ngành Cao đẳng & Trung cấp
DECLARE @CD_Oto INT      = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '6520207');
DECLARE @CD_Web INT      = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '6580202');
DECLARE @CD_Mang INT     = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '6580201');
DECLARE @CD_Log INT      = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '7340101');
DECLARE @CD_KeToan INT   = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '7340301');
DECLARE @CD_DuLich INT   = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '7810101');
DECLARE @CD_DienCN INT   = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '6520203');

DECLARE @TC_Oto INT      = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '5520207');
DECLARE @TC_CNTT INT     = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '5480201');
DECLARE @TC_DoHoa INT    = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '5580104');
DECLARE @TC_SacDep INT   = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '5510205');
DECLARE @TC_NhaHang INT  = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '5810202');
DECLARE @TC_DienLan INT  = (SELECT NganhID FROM NganhDaoTao WHERE MaNganh = '5520209');

-- Mã tổ hợp xét tuyển
DECLARE @TH_D01 INT      = (SELECT ToHopID FROM ToHopXetTuyen WHERE MaToHop = 'D01');
DECLARE @TH_C01 INT      = (SELECT ToHopID FROM ToHopXetTuyen WHERE MaToHop = 'C01');
DECLARE @TH_X02 INT      = (SELECT ToHopID FROM ToHopXetTuyen WHERE MaToHop = 'X02');
DECLARE @TH_TC INT       = (SELECT ToHopID FROM ToHopXetTuyen WHERE MaToHop = 'XHB_TC');

INSERT INTO NguyenVongDangKy (HoSoID, NganhID, ToHopID, ThuTuNguyenVong, TrangThaiNguyenVong)
VALUES
    -- HS01 (3 NV - Đã trúng tuyển NV1)
    (@HS1, @CD_Oto,     @TH_C01, 1, N'Trúng tuyển'),
    (@HS1, @CD_DienCN,  @TH_C01, 2, N'Không xét (Đã đỗ NV1)'),
    (@HS1, @CD_Mang,    @TH_X02, 3, N'Không xét (Đã đỗ NV1)'),

    -- HS02 (3 NV - Trượt NV1, Trúng tuyển NV2)
    (@HS2, @CD_DuLich,  @TH_D01, 1, N'Không đạt điểm chuẩn'),
    (@HS2, @CD_Log,     @TH_D01, 2, N'Trúng tuyển'),
    (@HS2, @CD_KeToan,  @TH_D01, 3, N'Không xét (Đã đỗ NV2)'),

    -- HS03 (2 NV - Đã duyệt hồ sơ, đang chờ xét tuyển)
    (@HS3, @CD_Web,     @TH_X02, 1, N'Chờ xét tuyển'),
    (@HS3, @CD_Mang,    @TH_X02, 2, N'Chờ xét tuyển'),

    -- HS04 (2 NV - Hồ sơ đang cần bổ sung minh chứng)
    (@HS4, @CD_KeToan,  @TH_D01, 1, N'Chờ duyệt hồ sơ'),
    (@HS4, @CD_Log,     @TH_D01, 2, N'Chờ duyệt hồ sơ'),

    -- HS05 (3 NV - Trung cấp 9+, đang chờ duyệt)
    (@HS5, @TC_Oto,     @TH_TC,  1, N'Chờ duyệt hồ sơ'),
    (@HS5, @TC_DienLan, @TH_TC,  2, N'Chờ duyệt hồ sơ'),
    (@HS5, @TC_CNTT,    @TH_TC,  3, N'Chờ duyệt hồ sơ'),

    -- HS06 (2 NV - Trung cấp 9+, đang chờ duyệt)
    (@HS6, @TC_SacDep,  @TH_TC,  1, N'Chờ duyệt hồ sơ'),
    (@HS6, @TC_NhaHang, @TH_TC,  2, N'Chờ duyệt hồ sơ'),

    -- HS07 (1 NV - Trung cấp 9+, mới đăng ký)
    (@HS7, @TC_CNTT,    @TH_TC,  1, N'Chờ duyệt hồ sơ'),

    -- HS08 (1 NV - Bị từ chối do sai điều kiện đầu vào)
    (@HS8, @CD_Web,     @TH_D01, 1, N'Không đủ điều kiện');


-- ============================================================================
-- 5. BẢNG BangCapDiemSo (ĐIỂM SỐ & ĐƯỜNG DẪN MINH CHỨNG)
-- ============================================================================

INSERT INTO BangCapDiemSo (
    HoSoID, LoaiBangCap, DiemTBMMon1, DiemTBMMon2, DiemTBMMon3, DiemTrungBinhCong,
    FileHocBaURL, FileCCCDMatTruocURL, FileCCCDMatSauURL, FileBangTotNghiepURL
)
VALUES
    -- Nhóm Cao đẳng (Tốt nghiệp THPT - Xét 3 môn)
    (@HS1, N'Tốt nghiệp THPT', 8.20, 7.50, 8.00, 7.90, '/Uploads/MinhChung/hs01_hocba.pdf', '/Uploads/MinhChung/hs01_cccd_truoc.jpg', '/Uploads/MinhChung/hs01_cccd_sau.jpg', '/Uploads/MinhChung/hs01_bang_thpt.jpg'),
    (@HS2, N'Tốt nghiệp THPT', 7.80, 8.10, 8.40, 8.10, '/Uploads/MinhChung/hs02_hocba.pdf', '/Uploads/MinhChung/hs02_cccd_truoc.jpg', '/Uploads/MinhChung/hs02_cccd_sau.jpg', '/Uploads/MinhChung/hs02_bang_thpt.jpg'),
    (@HS3, N'Tốt nghiệp THPT', 8.50, 7.20, 8.80, 8.17, '/Uploads/MinhChung/hs03_hocba.pdf', '/Uploads/MinhChung/hs03_cccd_truoc.jpg', '/Uploads/MinhChung/hs03_cccd_sau.jpg', '/Uploads/MinhChung/hs03_bang_thpt.jpg'),
    (@HS4, N'Tốt nghiệp THPT', 7.40, 7.90, 7.60, 7.63, '/Uploads/MinhChung/hs04_hocba_mo.jpg', '/Uploads/MinhChung/hs04_cccd_truoc.jpg', NULL, '/Uploads/MinhChung/hs04_gcntn.jpg'), -- Thiếu mặt sau CCCD -> Cần bổ sung
-- Nhóm Trung cấp 9+ (Tốt nghiệp THCS - Xét 2 môn Toán, Văn; Môn 3 để NULL)
(@HS5, N'Tốt nghiệp THCS', 7.60, 7.00, NULL, 7.30, '/Uploads/MinhChung/hs05_hocba_thcs.pdf', '/Uploads/MinhChung/hs05_cccd_truoc.jpg', '/Uploads/MinhChung/hs05_cccd_sau.jpg', '/Uploads/MinhChung/hs05_bang_thcs.jpg'),
(@HS6, N'Tốt nghiệp THCS', 8.00, 8.20, NULL, 8.10, '/Uploads/MinhChung/hs06_hocba_thcs.pdf', '/Uploads/MinhChung/hs06_cccd_truoc.jpg', '/Uploads/MinhChung/hs06_cccd_sau.jpg', '/Uploads/MinhChung/hs06_bang_thcs.jpg'),
(@HS7, N'Tốt nghiệp THCS', 6.80, 7.10, NULL, 6.95, '/Uploads/MinhChung/hs07_hocba_thcs.pdf', '/Uploads/MinhChung/hs07_cccd_truoc.jpg', '/Uploads/MinhChung/hs07_cccd_sau.jpg', NULL),
-- Hồ sơ bị từ chối (Chỉ có bằng THCS nhưng nộp nhầm bậc Cao đẳng)
(@HS8, N'Tốt nghiệp THCS', 7.50, 7.80, NULL, 7.65, '/Uploads/MinhChung/hs08_hocba_thcs.pdf', '/Uploads/MinhChung/hs08_cccd_truoc.jpg', '/Uploads/MinhChung/hs08_cccd_sau.jpg', '/Uploads/MinhChung/hs08_bang_thcs.jpg');


-- ============================================================================
-- 6. BẢNG LePhiTuyenSinh (MÔ PHỎNG GIAO DỊCH LỆ PHÍ XÉT TUYỂN)
-- ============================================================================


INSERT INTO LePhiTuyenSinh (
HoSoID, SoTien, PhuongThucThanhToan, MaGiaoDich, TrangThaiThanhToan, NgayThanhToan
)
VALUES
(@HS1, 30000, N'Chuyển khoản',      'VCB202608159901', N'Đã thanh toán', '2026-08-15 09:25:00'),
(@HS2, 30000, N'Tiền mặt tại quầy', 'PT202609020014',  N'Đã thanh toán', '2026-09-02 10:20:00'),
(@HS3, 30000, N'Chuyển khoản',      'MOMO202611058821',N'Đã thanh toán', '2026-11-05 08:50:00'),
(@HS4, 30000, N'Chuyển khoản',      'ACB202611107743', N'Đã thanh toán', '2026-11-10 15:35:00'),
(@HS5, 30000, N'Chuyển khoản',      'TPB202611186612', N'Đã thanh toán', '2026-11-18 14:05:00'),
(@HS6, 30000, N'Tiền mặt tại quầy', 'PT202611200009',  N'Đã thanh toán', '2026-11-20 10:15:00'),
(@HS7, 30000, N'Chuyển khoản',      'GD202611259988',  N'Chờ xác nhận',  NULL), -- Thí sinh mới tạo giao dịch, chờ cán bộ duyệt
(@HS8, 30000, N'Chuyển khoản',      'GD202611145521',  N'Hủy',           NULL); -- Hoàn/Hủy giao dịch do hồ sơ bị từ chối
GO

--7. 3 bảng giao dịch mô phỏng 5 phiên hội thoại đa kênh & đa đối tượng (Web, Zalo, App) với 10 lượt tin nhắn chi tiết, có đánh giá độ tin cậy NLP và nhãn phân loại (Học phí, Xét tuyển hồ sơ, Ngành đào tạo, Ký túc xá & Học bổng, Khác/Góp ý)

-- ============================================================================
-- BƯỚC 0: TRA CỨU KHÓA NGOẠI ĐỘNG TỪ CÁC BẢNG ĐÃ NẠP
-- ============================================================================
DECLARE @TS1 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079208001234'); -- Trần Minh Quân
DECLARE @TS4 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079308001122'); -- Châu Ngọc Bích
DECLARE @TS5 INT = (SELECT ThiSinhID FROM ThiSinh WHERE SoCCCD = '079211003344'); -- Nguyễn Gia Huy

-- 5 Nhãn NLP chuẩn khớp với model_baseline.joblib
DECLARE @Nhan_HocPhi INT    = (SELECT NhanNLPID FROM NhanPhanLoaiNLP WHERE MaNhan = 'Hoc_Phi');
DECLARE @Nhan_XetTuyen INT  = (SELECT NhanNLPID FROM NhanPhanLoaiNLP WHERE MaNhan = 'Xet_Tuyen_Ho_So');
DECLARE @Nhan_Nganh INT     = (SELECT NhanNLPID FROM NhanPhanLoaiNLP WHERE MaNhan = 'Nganh_Dao_Tao');
DECLARE @Nhan_KTX_HB INT    = (SELECT NhanNLPID FROM NhanPhanLoaiNLP WHERE MaNhan = 'Ky_Tuc_Xa_Hoc_Bong');
DECLARE @Nhan_Khac INT      = (SELECT NhanNLPID FROM NhanPhanLoaiNLP WHERE MaNhan = 'Khac_Gop_Y');

-- ============================================================================
-- 1. BẢNG HoiThoaiChat (5 PHIÊN HỘI THOẠI MẪU ĐA KÊNH & ĐA ĐỐI TƯỢNG)
-- ============================================================================
INSERT INTO HoiThoaiChat (MaPhien, ThiSinhID, NgayBatDau, KenhTuVan, DanhGiaHaiLong)
VALUES
    ('CHAT-20261110-001', @TS1,  '2026-11-10 08:30:00', N'Web',  5), -- Thí sinh đã đăng nhập, hài lòng 5 sao
    ('CHAT-20261112-002', @TS5,  '2026-11-12 14:15:00', N'Zalo', 5), -- Thí sinh hệ Trung cấp 9+, hài lòng 5 sao
    ('CHAT-20261115-003', NULL,  '2026-11-15 10:05:00', N'Web',  4), -- Khách vãng lai chưa đăng nhập (ThiSinhID = NULL)
    ('CHAT-20261118-004', @TS4,  '2026-11-18 16:20:00', N'Web',  4), -- Có tình huống Fallback & Cán bộ tư vấn hỗ trợ
    ('CHAT-20261122-005', NULL,  '2026-11-22 09:40:00', N'App',  NULL); -- Phiên chat mới, thí sinh chưa chấm sao

-- ============================================================================
-- 2. BẢNG TinNhanChiTiet (10 LƯỢT TIN NHẮN PHỦ ĐỦ 5 NHÃN + FALLBACK)
-- ============================================================================
DECLARE @HT1 INT = (SELECT HoiThoaiID FROM HoiThoaiChat WHERE MaPhien = 'CHAT-20261110-001');
DECLARE @HT2 INT = (SELECT HoiThoaiID FROM HoiThoaiChat WHERE MaPhien = 'CHAT-20261112-002');
DECLARE @HT3 INT = (SELECT HoiThoaiID FROM HoiThoaiChat WHERE MaPhien = 'CHAT-20261115-003');
DECLARE @HT4 INT = (SELECT HoiThoaiID FROM HoiThoaiChat WHERE MaPhien = 'CHAT-20261118-004');
DECLARE @HT5 INT = (SELECT HoiThoaiID FROM HoiThoaiChat WHERE MaPhien = 'CHAT-20261122-005');

INSERT INTO TinNhanChiTiet (
    HoiThoaiID, NguoiGui, NoiDungCauHoi, NoiDungTraLoi, ThoiGianGui, NhanNLPID, DoTinCaiNLP
)
VALUES
    -- Phiên 1 (@HT1): Hỏi về Ngành đào tạo & Học phí (Độ tin cậy cao > 0.85)
    (@HT1, N'User', 
     N'Ngành Công nghệ ô tô hệ Cao đẳng học trong bao lâu và ra trường làm ở đâu ạ?', 
     N'[Trợ lý AI - Ngành nghề đào tạo]: Ngành Công nghệ ô tô trình độ Cao đẳng tại Trường Cao đẳng Bách Nghệ TP.HCM có thời gian đào tạo là 2.5 năm (70% thực hành xưởng). Sau khi tốt nghiệp, bạn có thể làm Kỹ thuật viên chẩn đoán/sửa chữa tại các xưởng dịch vụ ô tô, đại lý chính hãng hoặc Cố vấn dịch vụ.', 
     '2026-11-10 08:30:15', @Nhan_Nganh, 0.9412),

    (@HT1, N'User', 
     N'Học phí ngành Công nghệ ô tô Cao đẳng một năm khoảng bao nhiêu tiền vậy thầy cô?', 
     N'[Trợ lý AI - Học phí & Lệ phí]: Học phí dự kiến ngành Công nghệ ô tô trình độ Cao đẳng là 13.000.000 VNĐ/năm học (đóng theo từng học kỳ). Lệ phí xét tuyển hồ sơ là 30.000 VNĐ/hồ sơ.', 
     '2026-11-10 08:32:00', @Nhan_HocPhi, 0.9185),

    -- Phiên 2 (@HT2): Thí sinh THCS hỏi về miễn học phí Nghị định 81 & Ký túc xá
    (@HT2, N'User', 
     N'Em mới tốt nghiệp THCS học Trung cấp 9+ có được miễn học phí theo Nghị định 81 không ạ?', 
     N'[Trợ lý AI - Học phí & Lệ phí]: Học sinh tốt nghiệp THCS học tiếp lên trình độ Trung cấp tại trường được hưởng chính sách miễn 100% học phí nghề theo quy định hiện hành của Nhà nước.', 
     '2026-11-12 14:15:30', @Nhan_HocPhi, 0.8950),

    (@HT2, N'User', 
     N'Trường mình ở cơ sở Hóc Môn có ký túc xá cho sinh viên ở tỉnh xa không ạ?', 
     N'[Trợ lý AI - Ký túc xá & Học bổng]: Nhà trường có khu nội trú và hỗ trợ giới thiệu chỗ ở an toàn cho học sinh, sinh viên ở xa tại Trụ sở chính Hóc Môn và các cơ sở đào tạo; đồng thời có học bổng khuyến khích học tập mỗi học kỳ.', 
     '2026-11-12 14:17:10', @Nhan_KTX_HB, 0.9640),

    -- Phiên 3 (@HT3): Khách vãng lai hỏi về Hồ sơ xét tuyển & Tổ hợp môn
    (@HT3, N'User', 
     N'Xét tuyển học bạ ngành Thiết kế trang web Cao đẳng cần chuẩn bị những giấy tờ gì và nộp mấy nguyện vọng?', 
     N'[Trợ lý AI - Xét tuyển & Hồ sơ]: Thí sinh được đăng ký tối đa 3 nguyện vọng trên 1 bộ hồ sơ. Hồ sơ gồm: Phiếu đăng ký xét tuyển, bản sao công chứng Bằng tốt nghiệp THPT (hoặc Giấy CNTN tạm thời), Học bạ THPT và CCCD.', 
     '2026-11-15 10:05:45', @Nhan_XetTuyen, 0.9520),

    (@HT3, N'User', 
     N'Thời hạn nộp hồ sơ xét tuyển đợt bổ sung cuối năm 2026 đến ngày nào thì chốt ạ?', 
     N'[Trợ lý AI - Xét tuyển & Hồ sơ]: Đợt 3 - Xét tuyển bổ sung cuối năm 2026 mở cổng nhận hồ sơ từ ngày 01/11/2026 đến hết ngày 31/12/2026.', 
     '2026-11-15 10:08:00', @Nhan_XetTuyen, 0.8875),

    -- Phiên 4 (@HT4): Báo lỗi web + Tình huống Fallback dưới ngưỡng (< 0.60) + Cán bộ tư vấn phản hồi
    (@HT4, N'User', 
     N'Em chào thầy cô, trang web nộp hồ sơ bị lỗi không tải được ảnh CCCD mặt sau ạ.', 
     N'[Trợ lý AI - Khác & Góp ý]: Cảm ơn bạn đã phản ánh. Hệ thống chỉ nhận tệp ảnh JPG/PNG/PDF dung lượng dưới 5MB. Nếu vẫn gặp sự cố, bạn có thể nhắn trực tiếp cho Cán bộ tuyển sinh hỗ trợ tải bổ sung nhé!', 
     '2026-11-18 16:20:20', @Nhan_Khac, 0.8430),

    (@HT4, N'User', 
     N'Cho em hỏi trường có chương trình liên kết xuất khẩu lao động sang Đức ngành điều dưỡng hay cơ khí ngay sau học kỳ 2 không?', 
     N'Chưa đủ thông tin trong tài liệu hiện có, vui lòng chuyển cán bộ tuyển sinh', -- Kích hoạt cơ chế Fallback chuẩn xác theo Quy tắc Kỹ thuật (DoTinCaiNLP = 0.4210 < 0.60)
     '2026-11-18 16:22:10', @Nhan_Nganh, 0.4210),

    (@HT4, N'CanBo', 
     NULL, -- Tin nhắn chủ động giải đáp từ Cán bộ Tư vấn (CB004 - Phạm Thị Thu Hà)
     N'[Cán bộ Tư vấn - Phạm Thị Thu Hà]: Chào Ngọc Bích, hiện tại Trường có liên kết doanh nghiệp giới thiệu việc làm trong nước và thực tập hưởng lương tại Nhật Bản/Đức đối với nhóm ngành Cơ khí - Ô tô sau khi hoàn thành chương trình. Cô đã nhắn chi tiết qua số điện thoại đăng ký của em nhé!', 
     '2026-11-18 16:35:00', NULL, NULL),

    -- Phiên 5 (@HT5): Khách vãng lai hỏi về Học bổng & Lời cảm ơn
    (@HT5, N'User', 
     N'Điều kiện để nhận học bổng khuyến khích học tập hoặc học bổng doanh nghiệp là gì ạ?', 
     N'[Trợ lý AI - Ký túc xá & Học bổng]: Sinh viên có điểm trung bình chung học tập từ loại Khá trở lên và điểm rèn luyện đạt loại Tốt sẽ được xét cấp học bổng khuyến khích học tập từng học kỳ cùng các suất tài trợ từ doanh nghiệp đối tác.', 
     '2026-11-22 09:40:30', @Nhan_KTX_HB, 0.9115),

    (@HT5, N'User', 
     N'Dạ em cảm ơn trợ lý tuyển sinh Bách Nghệ đã tư vấn rất nhiệt tình ạ!', 
     N'[Trợ lý AI - Khác & Góp ý]: Cảm ơn bạn đã quan tâm đến Trường Cao đẳng Bách Nghệ TP.HCM! Chúc bạn có một kỳ tuyển sinh thuận lợi và thành công.', 
     '2026-11-22 09:41:45', @Nhan_Khac, 0.9780);
GO

-- ============================================================================
-- 3. BẢNG NhatKyHeThong (10 LƯỢT TIN NHẮN PHỦ ĐỦ 5 NHÃN + FALLBACK)
-- ============================================================================

-- 1. Truy vấn tự động TaiKhoanID của Admin, Cán bộ và Thí sinh mẫu
DECLARE @TK_Admin INT   = (SELECT TaiKhoanID FROM TaiKhoan WHERE TenDangNhap = 'CB001');        -- Nguyễn Văn Minh (Admin)
DECLARE @TK_Duyet INT   = (SELECT TaiKhoanID FROM TaiKhoan WHERE TenDangNhap = 'CB002');        -- Trần Thị Lan Anh (Duyệt xét tuyển)
DECLARE @TK_SoHoa INT   = (SELECT TaiKhoanID FROM TaiKhoan WHERE TenDangNhap = 'CB003');        -- Lê Hoàng Nam (Số hóa hồ sơ)
DECLARE @TK_TS1 INT     = (SELECT TaiKhoanID FROM TaiKhoan WHERE TenDangNhap = '079208001234'); -- Trần Minh Quân (Thí sinh)
DECLARE @TK_TS4 INT     = (SELECT TaiKhoanID FROM TaiKhoan WHERE TenDangNhap = '079308001122'); -- Châu Ngọc Bích (Thí sinh)

-- 2. Chèn 8 bản ghi Audit Log khớp tiến trình thời gian với dữ liệu đã nạp
INSERT INTO NhatKyHeThong (
    TaiKhoanID, HanhDong, BangTienHanh, GiaTriCu, GiaTriMoi, ThoiGianThucHien, DiaChiIP
)
VALUES
    -- 1. Thí sinh TS1 nộp hồ sơ trực tuyến (INSERT -> GiaTriCu = NULL)
    (@TK_TS1, N'INSERT_HOSO', 'HoSoTuyenSinh', 
     NULL, 
     N'{"MaHoSo": "HS20260001", "ThiSinh": "Trần Minh Quân", "KieuNopHoSo": "Trực tuyến", "TrangThai": "Mới đăng ký"}', 
     '2026-08-15 09:20:00', '115.79.34.102'),

    -- 2. Cán bộ duyệt xác nhận giao dịch lệ phí của hồ sơ HS20260001
    (@TK_Duyet, N'XACNHAN_LEPHI', 'LePhiTuyenSinh', 
     N'{"MaHoSo": "HS20260001", "MaGiaoDich": "VCB202608159901", "TrangThaiThanhToan": "Chờ xác nhận"}', 
     N'{"MaHoSo": "HS20260001", "MaGiaoDich": "VCB202608159901", "TrangThaiThanhToan": "Đã thanh toán", "SoTien": 30000}', 
     '2026-08-15 09:25:00', '10.10.2.15'),

    -- 3. Cán bộ duyệt xét tuyển chốt trúng tuyển HS20260001
    (@TK_Duyet, N'DUYET_XETTUYEN', 'HoSoTuyenSinh', 
     N'{"MaHoSo": "HS20260001", "TrangThaiHoSo": "Đã duyệt"}', 
     N'{"MaHoSo": "HS20260001", "TrangThaiHoSo": "Trúng tuyển", "NguyenVongTrungTuyen": 1, "MaNganh": "6520207"}', 
     '2026-08-20 14:10:00', '10.10.2.15'),

    -- 4. Cán bộ số hóa nhập hộ hồ sơ giấy HS20260002 cho thí sinh ngoại tỉnh
    (@TK_SoHoa, N'INSERT_SOHOA', 'HoSoTuyenSinh', 
     NULL, 
     N'{"MaHoSo": "HS20260002", "ThiSinh": "Võ Thị Kim Oanh", "KieuNopHoSo": "Nhập hộ trực tiếp", "CanBoNhap": "CB003"}', 
     '2026-09-02 10:15:00', '10.10.2.21'),

    -- 5. Cán bộ duyệt chuyển trạng thái HS20260003 sang Đã duyệt
    (@TK_Duyet, N'DUYET_HOSO', 'HoSoTuyenSinh', 
     N'{"MaHoSo": "HS20260003", "TrangThaiHoSo": "Chờ duyệt"}', 
     N'{"MaHoSo": "HS20260003", "TrangThaiHoSo": "Đã duyệt", "NoiDungPhanHoi": "Đã đối soát học bạ và CCCD chính xác."}', 
     '2026-11-07 11:30:00', '10.10.2.15'),

    -- 6. Cán bộ duyệt yêu cầu bổ sung minh chứng cho HS20260004
    (@TK_Duyet, N'YEUCAU_BOSUNG', 'HoSoTuyenSinh', 
     N'{"MaHoSo": "HS20260004", "TrangThaiHoSo": "Chờ duyệt"}', 
     N'{"MaHoSo": "HS20260004", "TrangThaiHoSo": "Cần bổ sung", "LyDo": "Ảnh chụp học bạ lớp 12 bị mờ và thiếu mặt sau CCCD"}', 
     '2026-11-12 09:00:00', '10.10.2.15'),

    -- 7. Cán bộ duyệt từ chối HS20260008 do chưa tốt nghiệp THPT
    (@TK_Duyet, N'TUCHOI_HOSO', 'HoSoTuyenSinh', 
     N'{"MaHoSo": "HS20260008", "TrangThaiHoSo": "Chờ duyệt"}', 
     N'{"MaHoSo": "HS20260008", "TrangThaiHoSo": "Từ chối", "LyDo": "Chưa có bằng tốt nghiệp THPT hoặc tương đương"}', 
     '2026-11-16 15:40:00', '10.10.2.15'),

    -- 8. Admin mở cổng Đợt 3 tuyển sinh cuối năm 2026
    (@TK_Admin, N'UPDATE_DOT_TUYENSINH', 'DotTuyenSinh', 
     N'{"TenDot": "Đợt 3 - Xét tuyển bổ sung cuối năm 2026", "TrangThai": "Sắp mở"}', 
     N'{"TenDot": "Đợt 3 - Xét tuyển bổ sung cuối năm 2026", "TrangThai": "Đang mở"}', 
     '2026-11-01 07:30:00', '10.10.1.5');
GO
