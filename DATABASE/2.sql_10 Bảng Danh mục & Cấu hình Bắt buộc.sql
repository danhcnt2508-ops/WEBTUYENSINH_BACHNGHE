--1.Bảng Phòng/Khoa/Trung tâm trực thuộc trường, dùng để quản lý thông tin các phòng ban, khoa chuyên môn và trung tâm trực thuộc trường.
GO
INSERT INTO PhongBan (MaPhongBan, TenPhongBan, MoTa)
VALUES
    -- Khối Phòng chức năng
    ('P_TCHC', N'Phòng Tổ chức - Hành chính', N'Tham mưu, quản lý tổ chức bộ máy, nhân sự, thi đua khen thưởng; thực hiện công tác hành chính tổng hợp, văn thư, lưu trữ, pháp chế, cải cách hành chính và an ninh trật tự.'),
    ('P_KHTC', N'Phòng Kế hoạch - Tài chính', N'Tham mưu xây dựng kế hoạch tài chính - ngân sách, phương án tự chủ tài chính; quản lý tập trung hoạt động tài chính, kế toán, nguồn thu và chế độ bảo hiểm toàn trường.'),
    ('P_DT', N'Phòng Đào tạo', N'Tổ chức, quản lý công tác tuyển sinh, đào tạo các trình độ cao đẳng, trung cấp, trung học nghề; công tác khảo thí, cấp phát văn bằng, nghiên cứu khoa học và thư viện.'),
    ('P_QTTB', N'Phòng Quản trị thiết bị', N'Quản lý nhà đất, cơ sở vật chất, hạ tầng kỹ thuật, trang thiết bị; thực hiện đầu tư xây dựng, mua sắm, sửa chữa và phụ trách công tác PCCC, an toàn lao động.'),
    ('P_CTSV_BDCL', N'Phòng Công tác sinh viên – Bảo đảm chất lượng', N'Quản lý toàn diện người học, giáo dục tư tưởng, chủ nhiệm lớp, chế độ chính sách; vận hành hệ thống bảo đảm chất lượng, kiểm định và kiểm tra nội bộ, giám sát khảo thí.'),

    -- Khối Khoa chuyên môn
    ('K_KTD_TDH', N'Khoa Kỹ thuật điện - Tự động hóa', N'Quản lý chuyên môn và đào tạo nhóm ngành kỹ thuật điện, điện tử, điều khiển tự động, nhiệt lạnh, điện - nước và quản lý tòa nhà.'),
    ('K_CNTT', N'Khoa Công nghệ thông tin', N'Quản lý chuyên môn và đào tạo nhóm ngành máy tính, công nghệ thông tin, tin học ứng dụng, quản trị mạng, thiết kế web, đồ họa và lắp ráp máy tính.'),
    ('K_CK_OT', N'Khoa Cơ khí - Ô tô', N'Quản lý chuyên môn và đào tạo nhóm ngành cơ khí, chế tạo máy, cắt gọt kim loại, hàn, cơ điện tử và công nghệ kỹ thuật ô tô.'),
    ('K_KT_QT', N'Khoa Kinh tế - Quản trị', N'Quản lý chuyên môn và đào tạo nhóm ngành kinh tế, kế toán doanh nghiệp, tài chính - ngân hàng, quản trị kinh doanh, xuất nhập khẩu và logistics.'),
    ('K_DL_TM_TT', N'Khoa Du lịch - Thẩm mỹ - Thời trang', N'Quản lý chuyên môn và đào tạo nhóm ngành hướng dẫn du lịch, quản trị nhà hàng - khách sạn, chăm sóc sắc đẹp, may và thiết kế thời trang.'),
    ('K_KHCB', N'Khoa Khoa học cơ bản', N'Quản lý chuyên môn và giảng dạy khối môn học chung bắt buộc, chương trình văn hóa THPT hệ trung cấp và đào tạo các ngành ngôn ngữ (Tiếng Anh, Tiếng Trung).'),

    -- Khối Trung tâm trực thuộc
    ('TT_HTDN_SHLX', N'Trung tâm Hợp tác doanh nghiệp - Sát hạch lái xe', N'Kết nối doanh nghiệp, giới thiệu việc làm; tuyển sinh, đào tạo sơ cấp, thường xuyên, liên kết đào tạo và tổ chức đào tạo, sát hạch cấp giấy phép lái xe.');
GO

--2.Bảng Vai trò người dùng, dùng để quản lý các vai trò người dùng trong hệ thống.
INSERT INTO VaiTro (TenVaiTro, MoTa)
VALUES
    (N'Admin', N'Quản trị viên hệ thống: Toàn quyền quản lý tài khoản, phân quyền RBAC, danh mục (đợt, ngành, tổ hợp) và giám sát nhật ký hệ thống (Audit Log).'),
    (N'CanBoSoHoa', N'Cán bộ Số hóa: Hỗ trợ nhập liệu hồ sơ giấy và tải bổ sung tệp minh chứng (CCCD, học bạ, bằng tốt nghiệp) giúp thí sinh.'),
    (N'CanBoDuyetXetTuyen', N'Cán bộ Duyệt xét tuyển: Thẩm định hồ sơ, đối soát minh chứng điểm số, cập nhật trạng thái hồ sơ, xác nhận lệ phí và chạy luồng xét tuyển.'),
    (N'CanBoTuVan', N'Cán bộ Tư vấn: Theo dõi thống kê câu hỏi theo nhãn NLP, tiếp nhận và giải đáp tư vấn tuyển sinh chuyên sâu cho thí sinh.'),
    (N'ThiSinh', N'Thí sinh: Đăng ký tài khoản, tạo hồ sơ xét tuyển (1-3 nguyện vọng), tải minh chứng, khởi tạo lệ phí, tra cứu kết quả và trò chuyện với Trợ lý AI.');
GO

--3.Bảng Can bộ, dùng để quản lý thông tin cán bộ trong hệ thống.
-- Truy vấn tự động PhongBanID từ bảng PhongBan để đảm bảo đúng khóa ngoại
DECLARE @PhongDaoTaoID INT = (SELECT PhongBanID FROM PhongBan WHERE MaPhongBan = 'P_DT');
DECLARE @KhoaCNTTID INT = (SELECT PhongBanID FROM PhongBan WHERE MaPhongBan = 'K_CNTT');

INSERT INTO CanBo (MaCanBo, HoTen, Email, SoDienThoai, PhongBanID, ChucVu, TrangThai)
VALUES
    -- 01 Admin thuộc Khoa Công nghệ thông tin
    ('CB001', N'Nguyễn Văn Minh', 'minh.nv@bachnghe.edu.vn', '0903112233', @KhoaCNTTID, N'Giảng viên - Quản trị hệ thống', N'Đang làm việc'),

    -- 03 Cán bộ nghiệp vụ tuyển sinh thuộc Phòng Đào tạo
    ('CB002', N'Trần Thị Lan Anh', 'lananh.tt@bachnghe.edu.vn', '0908445566', @PhongDaoTaoID, N'Phó Trưởng phòng - Duyệt xét tuyển', N'Đang làm việc'),
    ('CB003', N'Lê Hoàng Nam', 'nam.lh@bachnghe.edu.vn', '0918778899', @PhongDaoTaoID, N'Chuyên viên - Số hóa hồ sơ', N'Đang làm việc'),
    ('CB004', N'Phạm Thị Thu Hà', 'ha.ptt@bachnghe.edu.vn', '0937990011', @PhongDaoTaoID, N'Chuyên viên - Tư vấn tuyển sinh', N'Đang làm việc');
GO
--4. TaiKhoan: Tạo tài khoản người dùng cho các cán bộ trong hệ thống.
-- 4.1. Truy vấn tự động CanBoID từ bảng CanBo
DECLARE @CB001_ID INT = (SELECT CanBoID FROM CanBo WHERE MaCanBo = 'CB001'); -- Nguyễn Văn Minh (Khoa CNTT)
DECLARE @CB002_ID INT = (SELECT CanBoID FROM CanBo WHERE MaCanBo = 'CB002'); -- Trần Thị Lan Anh (Phòng Đào tạo)
DECLARE @CB003_ID INT = (SELECT CanBoID FROM CanBo WHERE MaCanBo = 'CB003'); -- Lê Hoàng Nam (Phòng Đào tạo)
DECLARE @CB004_ID INT = (SELECT CanBoID FROM CanBo WHERE MaCanBo = 'CB004'); -- Phạm Thị Thu Hà (Phòng Đào tạo)

--4.2. Truy vấn tự động VaiTroID từ bảng VaiTro
DECLARE @Role_Admin INT = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'Admin');
DECLARE @Role_Duyet INT = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'CanBoDuyetXetTuyen');
DECLARE @Role_SoHoa INT = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'CanBoSoHoa');
DECLARE @Role_TuVan INT = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'CanBoTuVan');

--4.3. Chèn dữ liệu tài khoản Cán bộ / Admin
-- Ghi chú: Chuỗi MatKhauHash bên dưới là mã băm SHA-256 chuẩn của mật khẩu mặc định: "BachNghe@2026"
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, LoaiTaiKhoan, CanBoID, ThiSinhID, VaiTroID, TrangThaiKhoa)
VALUES
    ('CB001', '8d23cf6c86e834a7aa6eded54c26ce2bb2e74903538c61bdd5d2197997ab2f72', N'CanBo', @CB001_ID, NULL, @Role_Admin, 0),
    ('CB002', '8d23cf6c86e834a7aa6eded54c26ce2bb2e74903538c61bdd5d2197997ab2f72', N'CanBo', @CB002_ID, NULL, @Role_Duyet, 0),
    ('CB003', '8d23cf6c86e834a7aa6eded54c26ce2bb2e74903538c61bdd5d2197997ab2f72', N'CanBo', @CB003_ID, NULL, @Role_SoHoa, 0),
    ('CB004', '8d23cf6c86e834a7aa6eded54c26ce2bb2e74903538c61bdd5d2197997ab2f72', N'CanBo', @CB004_ID, NULL, @Role_TuVan, 0);
GO

--5. Phân quyền chức năng (RBAC) cho các vai trò người dùng trong hệ thống.
-- Lấy tự động VaiTroID của 5 nhóm vai trò
DECLARE @AdminID INT       = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'Admin');
DECLARE @SoHoaID INT       = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'CanBoSoHoa');
DECLARE @DuyetID INT       = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'CanBoDuyetXetTuyen');
DECLARE @TuVanID INT       = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'CanBoTuVan');
DECLARE @ThiSinhID INT     = (SELECT VaiTroID FROM VaiTro WHERE TenVaiTro = N'ThiSinh');

-- Quy ước cột BIT: 1 = Có quyền (C/R/U/D), 0 = Không có quyền
-- Thứ tự cột: (VaiTroID, TenManHinhFunction, QuyenXem [R], QuyenThem [C], QuyenSua [U], QuyenXoa [D])
INSERT INTO PhanQuyenChucNang (VaiTroID, TenManHinhFunction, QuyenXem, QuyenThem, QuyenSua, QuyenXoa)
VALUES
    -- 5.1. Quản lý Tài khoản & PII
    (@ThiSinhID, 'QL_TaiKhoan_PII',        1, 0, 1, 0), -- R, U (Cá nhân)
    (@SoHoaID,   'QL_TaiKhoan_PII',        1, 0, 0, 0), -- R
    (@DuyetID,   'QL_TaiKhoan_PII',        1, 0, 0, 0), -- R
    (@TuVanID,   'QL_TaiKhoan_PII',        1, 0, 0, 0), -- R
    (@AdminID,   'QL_TaiKhoan_PII',        1, 1, 1, 1), -- C, R, U, D

    -- 5.2. Đăng ký Hồ sơ & Nguyện vọng (1-3 NV)
    (@ThiSinhID, 'DangKy_HoSo_NguyenVong', 1, 1, 1, 0), -- C, R, U (Khi chưa khóa)
    (@SoHoaID,   'DangKy_HoSo_NguyenVong', 1, 0, 0, 0), -- R
    (@DuyetID,   'DangKy_HoSo_NguyenVong', 1, 0, 0, 0), -- R
    (@TuVanID,   'DangKy_HoSo_NguyenVong', 1, 0, 0, 0), -- R
    (@AdminID,   'DangKy_HoSo_NguyenVong', 1, 1, 1, 1), -- C, R, U, D

    -- 5.3. Tải Minh chứng Học bạ / Bằng cấp
    (@ThiSinhID, 'Tai_MinhChung_HocBa',    1, 1, 1, 0), -- C, R, U (Khi chưa duyệt)
    (@SoHoaID,   'Tai_MinhChung_HocBa',    1, 1, 1, 0), -- C, R, U
    (@DuyetID,   'Tai_MinhChung_HocBa',    1, 0, 0, 0), -- R
    (@TuVanID,   'Tai_MinhChung_HocBa',    1, 0, 0, 0), -- R
    (@AdminID,   'Tai_MinhChung_HocBa',    1, 1, 1, 1), -- C, R, U, D

    -- 5.4. Thẩm định & Chuyển Trạng thái Hồ sơ
    (@ThiSinhID, 'ThamDinh_Duyet_HoSo',    1, 0, 0, 0), -- R (Chỉ xem)
    (@SoHoaID,   'ThamDinh_Duyet_HoSo',    1, 0, 0, 0), -- R
    (@DuyetID,   'ThamDinh_Duyet_HoSo',    1, 1, 1, 0), -- C, R, U (Duyệt / Từ chối)
    (@TuVanID,   'ThamDinh_Duyet_HoSo',    1, 0, 0, 0), -- R
    (@AdminID,   'ThamDinh_Duyet_HoSo',    1, 1, 1, 1), -- C, R, U, D

    -- 5.5. Khởi tạo & Xác nhận Lệ phí
    (@ThiSinhID, 'QuanLy_LePhi',           1, 1, 0, 0), -- C, R (Tạo GD)
    (@SoHoaID,   'QuanLy_LePhi',           1, 0, 0, 0), -- R
    (@DuyetID,   'QuanLy_LePhi',           1, 1, 1, 0), -- C, R, U (Xác nhận đóng)
    (@TuVanID,   'QuanLy_LePhi',           1, 0, 0, 0), -- R
    (@AdminID,   'QuanLy_LePhi',           1, 1, 1, 1), -- C, R, U, D

    -- 5.6. Tra cứu Trạng thái & Kết quả
    (@ThiSinhID, 'TraCuu_KetQua',          1, 0, 0, 0), -- R (Mã hồ sơ / CCCD)
    (@SoHoaID,   'TraCuu_KetQua',          1, 0, 0, 0), -- R
    (@DuyetID,   'TraCuu_KetQua',          1, 0, 0, 0), -- R
    (@TuVanID,   'TraCuu_KetQua',          1, 0, 0, 0), -- R
    (@AdminID,   'TraCuu_KetQua',          1, 1, 1, 1), -- R (Trong bảng RBAC là R; nếu cần toàn quyền đổi thành 1,1,1,1)

    -- 5.7. Quản trị Danh mục (Đợt, Ngành, Tổ hợp)
    (@ThiSinhID, 'QuanTri_DanhMuc',        1, 0, 0, 0), -- R (Công khai)
    (@SoHoaID,   'QuanTri_DanhMuc',        1, 0, 0, 0), -- R
    (@DuyetID,   'QuanTri_DanhMuc',        1, 0, 0, 0), -- R
    (@TuVanID,   'QuanTri_DanhMuc',        1, 0, 0, 0), -- R
    (@AdminID,   'QuanTri_DanhMuc',        1, 1, 1, 1), -- C, R, U, D

    -- 5.8. Khung Chat Tư vấn NLP & Lịch sử Chat
    (@ThiSinhID, 'Chat_TuVan_NLP',         1, 1, 0, 0), -- C, R
    (@SoHoaID,   'Chat_TuVan_NLP',         1, 0, 0, 0), -- R
    (@DuyetID,   'Chat_TuVan_NLP',         1, 0, 0, 0), -- R
    (@TuVanID,   'Chat_TuVan_NLP',         1, 1, 1, 0), -- C, R, U (Xử lý tư vấn)
    (@AdminID,   'Chat_TuVan_NLP',         1, 1, 1, 1), -- C, R, U, D

    -- 5.9. Phân quyền RBAC & Nhật ký System (Audit Log)
    (@ThiSinhID, 'PhanQuyen_AuditLog',     0, 0, 0, 0), -- Không
    (@SoHoaID,   'PhanQuyen_AuditLog',     0, 0, 0, 0), -- Không
    (@DuyetID,   'PhanQuyen_AuditLog',     0, 0, 0, 0), -- Không
    (@TuVanID,   'PhanQuyen_AuditLog',     0, 0, 0, 0), -- Không
    (@AdminID,   'PhanQuyen_AuditLog',     1, 1, 1, 1); -- C, R, U, D
GO

--6. Bảng Danh mục Đợt tuyển sinh, dùng để quản lý các đợt tuyển sinh của trường.
INSERT INTO DotTuyenSinh (TenDot, NamHoc, NgayBatDau, NgayKetThuc, TrangThai)
VALUES
    -- Các đợt năm trước (2025) phục vụ tra cứu lịch sử & biểu đồ so sánh Dashboard
    (N'Đợt 1 - Xét tuyển học bạ năm 2025', 2025, '2025-03-01', '2025-07-31', N'Đã đóng'),
    (N'Đợt 2 - Xét tuyển bổ sung năm 2025', 2025, '2025-08-01', '2025-10-31', N'Đã đóng'),

    -- Các đợt năm học chính 2026-2027 (Phục vụ demo luồng nộp hồ sơ & xét tuyển)
    (N'Đợt 1 - Xét tuyển sớm học bạ năm 2026', 2026, '2026-03-01', '2026-06-30', N'Đã đóng'),
    (N'Đợt 2 - Xét tuyển chính thức năm 2026', 2026, '2026-07-01', '2026-10-31', N'Đã đóng'),
    (N'Đợt 3 - Xét tuyển bổ sung cuối năm 2026', 2026, '2026-11-01', '2026-12-31', N'Đang mở'),

    -- Đợt dự kiến năm 2027 (Kiểm thử trạng thái chưa mở cổng)
    (N'Đợt 1 - Tuyển sinh Cao đẳng, Trung cấp năm 2027', 2027, '2027-03-01', '2027-07-31', N'Sắp mở');
GO

--7. Bảng Danh mục Ngành đào tạo, dùng để quản lý các ngành đào tạo của trường.
-- 7.1. Nhóm ngành Cơ khí - Ô tô (7 ngành)
INSERT INTO NganhDaoTao (MaNganh, TenNganh, TrinhDoDaoTao, HocPhiDuKien, ThoiGianDaoTao, ChiTieuTuyenSinh, MotaChiTiet, ViTriViecLam, HinhAnhNganh, TrangThai)
VALUES 
('6520201', N'Cắt gọt kim loại', N'Cao đẳng', 12000000, N'2.5 năm', 50, N'Đào tạo kỹ thuật cắt gọt kim loại trình độ Cao đẳng', N'Vận hành máy CNC, gia công cơ khí chính xác', '/Content/Images/Nganh/cat_got_cd.jpg', N'Đang tuyển sinh'),
('5520201', N'Cắt gọt kim loại', N'Trung cấp', 9000000, N'1.5 năm', 110, N'Đào tạo kỹ thuật cắt gọt kim loại trình độ Trung cấp', N'Thợ cơ khí, vận hành máy truyền thống và CNC', '/Content/Images/Nganh/cat_got_tc.jpg', N'Đang tuyển sinh'),
('5520202', N'Công nghệ kỹ thuật cơ khí', N'Trung cấp', 9000000, N'1.5 năm', 60, N'Đào tạo kỹ thuật cơ khí tổng hợp', N'Kỹ thuật viên bảo dưỡng, lắp ráp cơ khí', '/Content/Images/Nganh/kt_co_khi.jpg', N'Đang tuyển sinh'),
('6520207', N'Công nghệ ô tô', N'Cao đẳng', 13000000, N'2.5 năm', 25, N'Đào tạo chuyên sâu về chẩn đoán và sửa chữa ô tô hiện đại', N'Kỹ thuật viên xưởng dịch vụ ô tô, cố vấn dịch vụ', '/Content/Images/Nganh/cn_oto_cd.jpg', N'Đang tuyển sinh'),
('5520207', N'Công nghệ ô tô', N'Trung cấp', 10000000, N'1.5 năm', 165, N'Đào tạo sửa chữa ô tô cơ bản và nâng cao', N'Thợ sửa chữa ô tô, điện ô tô', '/Content/Images/Nganh/cn_oto_tc.jpg', N'Đang tuyển sinh'),
('5520216', N'Bảo trì và sửa chữa Ô tô', N'Trung cấp', 10000000, N'1.5 năm', 140, N'Chuyên sâu về bảo dưỡng định kỳ và sửa chữa gầm máy ô tô', N'Thợ bảo dưỡng tại các gara và đại lý', '/Content/Images/Nganh/bao_tri_oto.jpg', N'Đang tuyển sinh'),
('5520204', N'Hàn', N'Trung cấp', 9000000, N'1.5 năm', 30, N'Đào tạo các công nghệ hàn hiện đại (MIG, TIG, Hàn điện)', N'Thợ hàn kết cấu thép, thợ hàn kỹ thuật cao', '/Content/Images/Nganh/han.jpg', N'Đang tuyển sinh');

-- 7.2. Nhóm ngành Kỹ thuật điện - Tự động hóa (15 ngành)
INSERT INTO NganhDaoTao (MaNganh, TenNganh, TrinhDoDaoTao, HocPhiDuKien, ThoiGianDaoTao, ChiTieuTuyenSinh, MotaChiTiet, ViTriViecLam, HinhAnhNganh, TrangThai)
VALUES
('6520202', N'Điện tử công nghiệp', N'Cao đẳng', 12000000, N'2.5 năm', 90, N'Đào tạo chuyên sâu về vi mạch, thiết bị điện tử và hệ thống tự động hóa công nghiệp', N'Kỹ thuật viên vận hành, bảo trì thiết bị điện tử công nghiệp', '/Content/Images/Nganh/dien_tu_cn_cd.jpg', N'Đang tuyển sinh'),
('5520205', N'Điện tử công nghiệp', N'Trung cấp', 9500000, N'1.5 năm', 70, N'Đào tạo lắp ráp, sửa chữa mạch điện và thiết bị điện tử dân dụng, công nghiệp', N'Thợ sửa chữa thiết bị điện tử, nhân viên kỹ thuật xưởng', '/Content/Images/Nganh/dien_tu_cn_tc.jpg', N'Đang tuyển sinh'),
('5520213', N'Công nghệ kỹ thuật điện tử truyền thông', N'Trung cấp', 9500000, N'1.5 năm', 60, N'Đào tạo hệ thống mạng viễn thông, truyền dẫn tín hiệu', N'Nhân viên kỹ thuật mạng viễn thông, cáp quang', '/Content/Images/Nganh/dt_truyen_thong.jpg', N'Đang tuyển sinh'),
('5520214', N'Công nghệ kỹ thuật điều khiển Tự động', N'Trung cấp', 10000000, N'1.5 năm', 100, N'Đào tạo hệ thống lập trình PLC, robot công nghiệp và dây chuyền tự động', N'Kỹ thuật viên tự động hóa dây chuyền sản xuất', '/Content/Images/Nganh/tu_dong_hoa.jpg', N'Đang tuyển sinh'),
('5520215', N'Công nghệ kỹ thuật cơ điện tử', N'Trung cấp', 10000000, N'1.5 năm', 70, N'Kết hợp cơ khí chính xác, điện tử và máy tính', N'Kỹ thuật viên vận hành hệ thống cơ điện tử thông minh', '/Content/Images/Nganh/co_dien_tu.jpg', N'Đang tuyển sinh'),
('5520208', N'Công nghệ kỹ thuật điện, điện tử', N'Trung cấp', 9500000, N'1.5 năm', 70, N'Đào tạo hệ thống điện dân dụng và công nghiệp cơ bản', N'Thợ điện công trình, kỹ thuật viên điện', '/Content/Images/Nganh/dien_dien_tu.jpg', N'Đang tuyển sinh'),
('6520203', N'Điện công nghiệp', N'Cao đẳng', 12000000, N'2.5 năm', 30, N'Thiết kế, lắp đặt hệ thống cung cấp điện nhà máy, xí nghiệp', N'Cán bộ kỹ thuật hệ thống điện nhà xưởng', '/Content/Images/Nganh/dien_cong_nghiep_cd.jpg', N'Đang tuyển sinh'),
('5520211', N'Điện công nghiệp', N'Trung cấp', 9000000, N'1.5 năm', 145, N'Lắp đặt hệ thống điện động lực và chiếu sáng công nghiệp', N'Thợ lắp đặt điện công nghiệp và dân dụng', '/Content/Images/Nganh/dien_cong_nghiep_tc.jpg', N'Đang tuyển sinh'),
('6520204', N'Kỹ thuật máy lạnh và điều hòa không khí', N'Cao đẳng', 12500000, N'2.5 năm', 30, N'Thiết kế và thi công hệ thống HVAC, kho lạnh thương mại', N'Kỹ sư thiết kế, giám sát hệ thống lạnh công nghiệp', '/Content/Images/Nganh/may_lanh_cd.jpg', N'Đang tuyển sinh'),
('5520209', N'Kỹ thuật máy lạnh và điều hòa không khí', N'Trung cấp', 9500000, N'1.5 năm', 30, N'Lắp đặt, sửa chữa hệ thống điều hòa không khí dân dụng và trung tâm', N'Thợ sửa chữa và lắp đặt điều hòa, kho lạnh', '/Content/Images/Nganh/may_lanh_tc.jpg', N'Đang tuyển sinh'),
('5520221', N'Kỹ thuật lắp đặt điện và điều khiển trong công nghiệp', N'Trung cấp', 9500000, N'1.5 năm', 35, N'Thi công tủ điện điều khiển, hệ thống điện tự động nhà máy', N'Thợ lắp ráp tủ điện, thi công cơ điện M&E', '/Content/Images/Nganh/lap_dat_dien.jpg', N'Đang tuyển sinh'),
('5520217', N'Công nghệ kỹ thuật nhiệt (Điện lạnh)', N'Trung cấp', 9500000, N'1.5 năm', 100, N'Chuyên sâu về hệ thống nhiệt, lò hơi và thiết bị trao đổi nhiệt', N'Kỹ thuật viên vận hành hệ thống nhiệt nhà máy', '/Content/Images/Nganh/ky_thuat_nhiet.jpg', N'Đang tuyển sinh'),
('5520218', N'Điện công nghiệp và dân dụng', N'Trung cấp', 9000000, N'1.5 năm', 100, N'Tổng hợp kiến thức điện nhà ở và hệ thống công nghiệp nhỏ', N'Thợ điện dân dụng và công nghiệp đa năng', '/Content/Images/Nganh/dien_dd_cn.jpg', N'Đang tuyển sinh'),
('5520219', N'Quản lý tòa nhà', N'Trung cấp', 9000000, N'1.5 năm', 50, N'Vận hành hệ thống kỹ thuật tòa nhà thông minh (BMS, PCCC, Điện nước)', N'Nhân viên kỹ thuật vận hành tòa nhà chung cư, văn phòng', '/Content/Images/Nganh/quan_ly_toa_nhap.jpg', N'Đang tuyển sinh'),
('5520220', N'Điện - Nước', N'Trung cấp', 9000000, N'1.5 năm', 50, N'Thi công hệ thống cấp thoát nước và điện sinh hoạt', N'Thợ thi công hệ thống điện nước công trình', '/Content/Images/Nganh/dien_nuoc.jpg', N'Đang tuyển sinh');

-- 7.3. Nhóm ngành Công nghệ thông tin - CNTT (9 ngành)
INSERT INTO NganhDaoTao (MaNganh, TenNganh, TrinhDoDaoTao, HocPhiDuKien, ThoiGianDaoTao, ChiTieuTuyenSinh, MotaChiTiet, ViTriViecLam, HinhAnhNganh, TrangThai)
VALUES 
('6580201', N'Quản trị mạng máy tính', N'Cao đẳng', 12500000, N'2.5 năm', 20, N'Đào tạo quản trị hệ thống mạng, bảo mật và an toàn thông tin doanh nghiệp', N'Quản trị mạng, kỹ sư an ninh mạng doanh nghiệp', '/Content/Images/Nganh/qt_mang_cd.jpg', N'Đang tuyển sinh'),
('5580201', N'Quản trị mạng máy tính', N'Trung cấp', 9500000, N'1.5 năm', 55, N'Lắp đặt, vận hành và xử lý sự cố hệ thống mạng LAN/WAN', N'Kỹ thuật viên quản trị hệ thống mạng cơ sở', '/Content/Images/Nganh/qt_mang_tc.jpg', N'Đang tuyển sinh'),
('6580202', N'Thiết kế trang web', N'Cao đẳng', 12500000, N'2.5 năm', 20, N'Đào tạo lập trình Front-end và Back-end, xây dựng ứng dụng web hiện đại', N'Lập trình viên Web, chuyên viên phát triển giao diện', '/Content/Images/Nganh/thiet_ke_web_cd.jpg', N'Đang tuyển sinh'),
('5580202', N'Thiết kế trang web', N'Trung cấp', 9500000, N'1.5 năm', 20, N'Thiết kế giao diện và xây dựng website cơ bản bằng WordPress, HTML/CSS', N'Nhân viên thiết kế và quản trị website', '/Content/Images/Nganh/thiet_ke_web_tc.jpg', N'Đang tuyển sinh'),
('6540101', N'Kỹ thuật sửa chữa, lắp ráp máy tính', N'Cao đẳng', 12000000, N'2.5 năm', 20, N'Chẩn đoán, bảo trì và sửa chữa phần cứng máy tính, thiết bị ngoại vi', N'Kỹ thuật viên phần cứng, bảo hành máy tính', '/Content/Images/Nganh/sua_chua_pc_cd.jpg', N'Đang tuyển sinh'),
('5540101', N'Kỹ thuật sửa chữa, lắp ráp máy tính', N'Trung cấp', 9000000, N'1.5 năm', 250, N'Lắp ráp, cài đặt phần mềm và xử lý sự cố máy tính cá nhân', N'Thợ kỹ thuật lắp ráp và sửa chữa máy tính', '/Content/Images/Nganh/sua_chua_pc_tc.jpg', N'Đang tuyển sinh'),
('5480201', N'Công nghệ thông tin (Ứng dụng phần mềm)', N'Trung cấp', 9500000, N'1.5 năm', 75, N'Ứng dụng phần mềm, lập trình ứng dụng cơ bản phục vụ doanh nghiệp', N'Lập trình viên ứng dụng, nhân viên IT phần mềm', '/Content/Images/Nganh/cntt_udpm.jpg', N'Đang tuyển sinh'),
('5480202', N'Tin học ứng dụng', N'Trung cấp', 9000000, N'1.5 năm', 75, N'Sử dụng thành thạo các phần mềm văn phòng, cơ sở dữ liệu và đồ họa ứng dụng', N'Nhân viên văn phòng, chuyên viên xử lý dữ liệu', '/Content/Images/Nganh/tin_hoc_ud.jpg', N'Đang tuyển sinh'),
('5580104', N'Thiết kế đồ họa', N'Trung cấp', 9500000, N'1.5 năm', 100, N'Đào tạo thiết kế ấn phẩm quảng cáo, nhận diện thương hiệu với Photoshop, Illustrator', N'Chuyên viên thiết kế đồ họa 2D, nhân viên chế bản điện tử', '/Content/Images/Nganh/thiet_ke_do_hoa.jpg', N'Đang tuyển sinh');

-- 7.4. Nhóm ngành Kinh tế - Quản trị (9 ngành)
INSERT INTO NganhDaoTao (MaNganh, TenNganh, TrinhDoDaoTao, HocPhiDuKien, ThoiGianDaoTao, ChiTieuTuyenSinh, MotaChiTiet, ViTriViecLam, HinhAnhNganh, TrangThai)
VALUES 
('7340301', N'Kế toán doanh nghiệp', N'Cao đẳng', 11000000, N'2.5 năm', 30, N'Đào tạo chuyên sâu nghiệp vụ kế toán tài chính, kiểm toán nội bộ và thuế doanh nghiệp', N'Kế toán tổng hợp, chuyên viên thuế, kiểm toán viên', '/Content/Images/Nganh/ke_toan_dn_cd.jpg', N'Đang tuyển sinh'),
('5340301', N'Kế toán doanh nghiệp', N'Trung cấp', 8500000, N'1.5 năm', 130, N'Đào tạo hạch toán kế toán, lập báo cáo tài chính cơ bản', N'Kế toán phần hành, kế toán kho, thủ quỹ', '/Content/Images/Nganh/ke_toan_dn_tc.jpg', N'Đang tuyển sinh'),
('5340303', N'Kế toán xây dựng', N'Trung cấp', 8500000, N'1.5 năm', 30, N'Đào tạo chuyên sâu hạch toán chi phí và quyết toán công trình xây dựng', N'Kế toán công trình, kế toán xây dựng', '/Content/Images/Nganh/ke_toan_xd.jpg', N'Đang tuyển sinh'),
('7340101', N'Logistics', N'Cao đẳng', 12000000, N'2.5 năm', 35, N'Đào tạo quản lý chuỗi cung ứng, vận tải đa phương thức và thủ tục hải quan', N'Chuyên viên logistics, nhân viên xuất nhập khẩu', '/Content/Images/Nganh/logistics_cd.jpg', N'Đang tuyển sinh'),
('5340101', N'Logistics', N'Trung cấp', 9000000, N'1.5 năm', 30, N'Quản lý kho bãi, điều phối vận chuyển và khai báo hải quan cơ bản', N'Nhân viên kho, điều vận, nhân viên chứng từ logistics', '/Content/Images/Nganh/logistics_tc.jpg', N'Đang tuyển sinh'),
('5340201', N'Tài chính - Ngân hàng', N'Trung cấp', 8500000, N'1.5 năm', 50, N'Nghiệp vụ tín dụng, giao dịch viên ngân hàng và dịch vụ tài chính cá nhân', N'Giao dịch viên ngân hàng, nhân viên tư vấn tài chính', '/Content/Images/Nganh/tai_chinh_nh.jpg', N'Đang tuyển sinh'),
('5340401', N'Quản trị kinh doanh', N'Trung cấp', 8500000, N'1.5 năm', 70, N'Quản trị doanh nghiệp, kỹ năng bán hàng và chăm sóc khách hàng', N'Nhân viên kinh doanh, trợ lý quản lý, chuyên viên sales', '/Content/Images/Nganh/qt_kinh_doanh.jpg', N'Đang tuyển sinh'),
('5340402', N'Kinh doanh thương mại và dịch vụ', N'Trung cấp', 8500000, N'1.5 năm', 100, N'Tổ chức hoạt động thương mại, quản lý bán lẻ và dịch vụ khách hàng', N'Nhân viên kinh doanh thương mại, quản lý cửa hàng', '/Content/Images/Nganh/kd_thuong_mai.jpg', N'Đang tuyển sinh'),
('5340403', N'Kinh doanh xuất nhập khẩu', N'Trung cấp', 8500000, N'1.5 năm', 50, N'Nghiệp vụ ngoại thương, thanh toán quốc tế và soạn thảo hợp đồng thương mại', N'Nhân viên xuất nhập khẩu, nhân viên purchasing', '/Content/Images/Nganh/kd_xnk.jpg', N'Đang tuyển sinh');

-- 7.5. Nhóm ngành Du lịch - Thẩm mỹ - Thời trang (7 ngành)
INSERT INTO NganhDaoTao (MaNganh, TenNganh, TrinhDoDaoTao, HocPhiDuKien, ThoiGianDaoTao, ChiTieuTuyenSinh, MotaChiTiet, ViTriViecLam, HinhAnhNganh, TrangThai)
VALUES 
('7810101', N'Hướng dẫn du lịch', N'Cao đẳng', 12000000, N'2.5 năm', 25, N'Đào tạo nghiệp vụ hướng dẫn viên du lịch nội địa và quốc tế, kỹ năng tổ chức tour', N'Hướng dẫn viên du lịch, chuyên viên điều hành tour', '/Content/Images/Nganh/hd_du_lich_cd.jpg', N'Đang tuyển sinh'),
('5810101', N'Hướng dẫn du lịch', N'Trung cấp', 9000000, N'1.5 năm', 125, N'Đào tạo kỹ năng giao tiếp, thuyết minh và tuyến điểm du lịch', N'Hướng dẫn viên nội địa, nhân viên sự kiện du lịch', '/Content/Images/Nganh/hd_du_lich_tc.jpg', N'Đang tuyển sinh'),
('5810103', N'Quản trị du lịch MICE', N'Trung cấp', 9500000, N'1.5 năm', 50, N'Tổ chức và quản lý các sự kiện, hội nghị, hội thảo kết hợp du lịch', N'Chuyên viên tổ chức sự kiện, điều phối MICE', '/Content/Images/Nganh/du_lich_mice.jpg', N'Đang tuyển sinh'),
('7810202', N'Quản trị nhà hàng', N'Cao đẳng', 12500000, N'2.5 năm', 25, N'Quản lý vận hành nhà hàng, dịch vụ ẩm thực và pha chế chuyên nghiệp', N'Quản lý nhà hàng, giám sát bộ phận ẩm thực', '/Content/Images/Nganh/qt_nha_hang_cd.jpg', N'Đang tuyển sinh'),
('5810202', N'Nghiệp vụ nhà hàng', N'Trung cấp', 9000000, N'1.5 năm', 50, N'Đào tạo kỹ năng phục vụ bàn, quầy bar và quy trình đón tiếp khách hàng', N'Nhân viên phục vụ nhà hàng, bartender', '/Content/Images/Nganh/nv_nha_hang.jpg', N'Đang tuyển sinh'),
('5510205', N'Tạo mẫu và chăm sóc sắc đẹp', N'Trung cấp', 10500000, N'1.5 năm', 50, N'Đào tạo kỹ thuật chăm sóc da, trang điểm, tạo mẫu tóc và spa chuyên nghiệp', N'Chuyên viên thẩm mỹ, kỹ thuật viên spa, Makeup Artist', '/Content/Images/Nganh/cham_soc_sac_dep.jpg', N'Đang tuyển sinh'),
('5540201', N'May thời trang', N'Trung cấp', 9000000, N'1.5 năm', 40, N'Thiết kế rập, kỹ thuật cắt may công nghiệp và thủ công cao cấp', N'Thợ may mẫu, kỹ thuật viên phòng kỹ thuật may', '/Content/Images/Nganh/may_thoi_trang.jpg', N'Đang tuyển sinh');

-- 7.6. Nhóm ngành Ngôn ngữ (2 ngành)
INSERT INTO NganhDaoTao (MaNganh, TenNganh, TrinhDoDaoTao, HocPhiDuKien, ThoiGianDaoTao, ChiTieuTuyenSinh, MotaChiTiet, ViTriViecLam, HinhAnhNganh, TrangThai)
VALUES
('220206', N'Tiếng Anh', N'Trung cấp', 10500000, N'1.5 năm', 50, N'Sử dụng tốt các kỹ năng nghe, nói, đọc, viết Tiếng Anh trong giao tiếp thương mại và văn phòng. Soạn thảo văn bản, email bằng Tiếng Anh; hỗ trợ biên dịch tài liệu cơ bản và giao tiếp tốt với khách hàng nước ngoài.', N'Nhân viên lễ tân/hành chính công ty nước ngoài, Nhân viên chăm sóc khách hàng quốc tế, Trợ lý văn phòng sử dụng ngoại ngữ, Nhân viên bán hàng miễn thuế.', '/Content/Images/Nganh/tieng_anh.jpg', N'Đang tuyển sinh'),
('220209', N'Tiếng Trung Quốc', N'Trung cấp', 10000000, N'1.5 năm', 50, N'Sử dụng thành thạo Tiếng Trung thương mại (nghe, nói, đọc, đánh máy văn bản). Đón tiếp khách, hỗ trợ giao dịch, trao đổi công việc bằng Tiếng Trung và biên dịch các biểu mẫu thông thường tại doanh nghiệp.', N'Nhân viên văn phòng doanh nghiệp Trung/Đài, Trợ lý hành chính, Nhân viên dịch vụ khách hàng nói tiếng Trung, Nhân viên hướng dẫn mua sắm cho khách Trung Quốc.', '/Content/Images/Nganh/tieng_Trung_Quoc.jpg', N'Đang tuyển sinh');
GO

-- Kiểm tra tổng số ngành đã nạp (Trả về đúng 49 ngành)
SELECT TrinhDoDaoTao, COUNT(*) AS SoLuongNganh, SUM(ChiTieuTuyenSinh) AS TongChiTieu
FROM NganhDaoTao
GROUP BY TrinhDoDaoTao;
GO

-- 8.Bảng Danh mục Tổ hợp xét tuyển, dùng để quản lý các tổ hợp xét tuyển của trường.
INSERT INTO ToHopXetTuyen (MaToHop, TenToHop, MoTa)
VALUES
    -- 10 Tổ hợp xét tuyển trình độ Cao đẳng (Áp dụng cho cả xét điểm thi tốt nghiệp THPT & xét học bạ lớp 12)
    ('B03', N'Toán - Ngữ văn - Sinh học', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('C01', N'Toán - Ngữ văn - Vật lý', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('C02', N'Toán - Ngữ văn - Hóa học', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('C03', N'Toán - Ngữ văn - Lịch sử', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('C04', N'Toán - Ngữ văn - Địa lý', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('C14', N'Toán - Ngữ văn - Giáo dục công dân', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('D01', N'Toán - Ngữ văn - Tiếng Anh', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('X01', N'Toán - Ngữ văn - Giáo dục kinh tế và pháp luật', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('X02', N'Toán - Ngữ văn - Tin học', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),
    ('X03', N'Toán - Ngữ văn - Công nghệ công nghiệp', N'Xét tuyển Cao đẳng (Điểm thi tốt nghiệp THPT hoặc Điểm TB cả năm lớp 12)'),

    -- Tổ hợp xét tuyển trình độ Trung cấp & Cao đẳng liên thông
    ('XHB_TC', N'Toán - Ngữ văn (Học bạ lớp 9)', N'Xét tuyển Trung cấp chính quy căn cứ Điểm TB cả năm lớp 9 (Môn 1: Toán, Môn 2: Văn)'),
    ('XHB_LT', N'Kết quả học Trung cấp & Văn hóa THPT', N'Xét tuyển Cao đẳng liên thông căn cứ kết quả học tập Trung cấp và học bạ văn hóa THPT');
GO
-- 9. Bảng Trang thái Hồ sơ, dùng để quản lý các trạng thái của hồ sơ xét tuyển.
INSERT INTO TrangThaiHoSo (TenTrangThai, MauHienThi)
VALUES
    (N'Mới đăng ký', 'secondary'),  -- Hồ sơ thí sinh vừa khởi tạo / nộp lên hệ thống, chờ tiếp nhận
    (N'Chờ duyệt',   'info'),       -- Hồ sơ đã đủ thông tin/lệ phí, đang trong hàng đợi cán bộ thẩm định
    (N'Cần bổ sung', 'warning'),    -- Hồ sơ thiếu minh chứng hoặc sai lệch điểm, yêu cầu thí sinh cập nhật
    (N'Đã duyệt',    'primary'),    -- Hồ sơ hợp lệ, đã được cán bộ thẩm định thông qua để chạy xét tuyển
    (N'Trúng tuyển', 'success'),    -- Hồ sơ đạt điểm chuẩn và trúng tuyển chính thức
    (N'Từ chối',     'danger');     -- Hồ sơ không đủ điều kiện / không đạt điểm chuẩn xét tuyển
GO

--10. Bảng NhanPhanLoaiNLP, dùng để quản lý các nhãn phân loại NLP (Natural Language Processing) trong Chatbot tư vấn tuyển sinh.
INSERT INTO NhanPhanLoaiNLP (MaNhan, TenNhan, MoTaNghiepVu)
VALUES
    ('Hoc_Phi', N'Học phí & Lệ phí', N'Các câu hỏi về mức thu học phí theo kỳ/năm, lệ phí xét tuyển, phương thức đóng phí và chính sách miễn, giảm học phí theo Nghị định 81 (hệ Trung cấp 9+).'),
    ('Xet_Tuyen_Ho_So', N'Xét tuyển & Hồ sơ', N'Các câu hỏi về điều kiện đầu vào, phương thức xét tuyển (học bạ, điểm thi), giấy tờ hồ sơ cần chuẩn bị, cách nộp trực tuyến, thời hạn và tra cứu kết quả.'),
    ('Nganh_Dao_Tao', N'Ngành nghề đào tạo', N'Các câu hỏi tìm hiểu về danh mục 49 ngành/nghề đào tạo, chương trình học, thời gian đào tạo (2.5 năm Cao đẳng / 1.5 năm Trung cấp), thực hành xưởng và cơ hội việc làm.'),
    ('Ky_Tuc_Xa_Hoc_Bong', N'Ký túc xá & Học bổng', N'Các câu hỏi về chỗ ở nội trú, ký túc xá tại các cơ sở học tập, phương tiện đi lại và các suất học bổng khuyến khích học tập, học bổng tài trợ doanh nghiệp.'),
    ('Khac_Gop_Y', N'Khác & Góp ý hệ thống', N'Các lời chào hỏi mở đầu, cảm ơn, phản hồi chất lượng phục vụ, báo lỗi kỹ thuật cổng nộp hồ sơ trực tuyến hoặc câu hỏi ngoài phạm vi tuyển sinh.');
GO