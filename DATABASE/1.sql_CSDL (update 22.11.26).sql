-- ============================================================================
-- HỆ THỐNG SỐ HÓA QUY TRÌNH TIẾP NHẬN HỒ SƠ & TRỢ LÝ TƯ VẤN TUYỂN SINH
-- TRƯỜNG CAO ĐẲNG BÁCH NGHỆ TP.HỒ CHÍ MINH
-- Phiên bản: T-SQL Hiệu chỉnh Hoàn chỉnh (21 Bảng - Chuẩn 3NF)
-- ============================================================================

CREATE DATABASE WEBTUYENSINH_BACHNGHE;
GO

USE WEBTUYENSINH_BACHNGHE;
GO

-- ============================================================================
-- TẦNG 1: CÁC BẢNG DANH MỤC ĐỘC LẬP (KHÔNG CHỨA KHÓA NGOẠI - 8 BẢNG)
-- ============================================================================

-- 1. Bảng ThiSinh (Nhóm 1 - Đã gộp thông tin địa chỉ tạm trú)
CREATE TABLE ThiSinh (
    ThiSinhID INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh NVARCHAR(10),
    SoCCCD VARCHAR(12) NOT NULL UNIQUE,
    DanToc NVARCHAR(50),
    SoDienThoai VARCHAR(15),
    DiaChiThuongTruXa NVARCHAR(100),
    DiaChiThuongTruTinh NVARCHAR(100),
    DiaChiTamTruXa NVARCHAR(100) NULL,
    DiaChiTamTruTinh NVARCHAR(100) NULL,
    AnhThe VARCHAR(255)
);

-- 2. Bảng DotTuyenSinh (Nhóm 1 - Bổ sung ràng buộc ngày hợp lệ)
CREATE TABLE DotTuyenSinh (
    DotTuyenSinhID INT IDENTITY(1,1) PRIMARY KEY,
    TenDot NVARCHAR(100) NOT NULL,
    NamHoc INT NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    TrangThai NVARCHAR(50),
    CONSTRAINT CK_Dot_Ngay CHECK (NgayKetThuc >= NgayBatDau)
);

-- 3. Bảng NganhDaoTao (Nhóm 1 - Đã gộp Trình độ đào tạo & thông tin mô tả)
CREATE TABLE NganhDaoTao (
    NganhID INT IDENTITY(1,1) PRIMARY KEY,
    MaNganh VARCHAR(20) NOT NULL UNIQUE,
    TenNganh NVARCHAR(100) NOT NULL,
    TrinhDoDaoTao NVARCHAR(50) NULL,       -- Cao đẳng, Trung cấp, Sơ cấp
    HocPhiDuKien DECIMAL(18,2),
    ThoiGianDaoTao NVARCHAR(50),
    ChiTieuTuyenSinh INT,
    MotaChiTiet NVARCHAR(MAX) NULL,
    ViTriViecLam NVARCHAR(500) NULL,
    HinhAnhNganh NVARCHAR(500) NULL,
    TrangThai NVARCHAR(50)
);

-- 4. Bảng ToHopXetTuyen (Nhóm 1)
CREATE TABLE ToHopXetTuyen (
    ToHopID INT IDENTITY(1,1) PRIMARY KEY,
    MaToHop VARCHAR(20) NOT NULL UNIQUE,
    TenToHop NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255)
);

-- 5. Bảng TrangThaiHoSo (Nhóm 1)
CREATE TABLE TrangThaiHoSo (
    TrangThaiHoSoID INT IDENTITY(1,1) PRIMARY KEY,
    TenTrangThai NVARCHAR(50) NOT NULL,
    MauHienThi VARCHAR(20)
);

-- 6. Bảng PhongBan (Nhóm 2)
CREATE TABLE PhongBan (
    PhongBanID INT IDENTITY(1,1) PRIMARY KEY,
    MaPhongBan VARCHAR(20) NOT NULL UNIQUE,
    TenPhongBan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255)
);

-- 7. Bảng VaiTro (Nhóm 2)
CREATE TABLE VaiTro (
    VaiTroID INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL UNIQUE,
    MoTa NVARCHAR(255)
);

-- 8. Bảng NhanPhanLoaiNLP (Nhóm 3)
CREATE TABLE NhanPhanLoaiNLP (
    NhanNLPID INT IDENTITY(1,1) PRIMARY KEY,
    MaNhan VARCHAR(50) NOT NULL UNIQUE,
    TenNhan NVARCHAR(100) NOT NULL,
    MoTaNghiepVu NVARCHAR(255)
);
GO

-- ============================================================================
-- TẦNG 2: QUẢN TRỊ CÁN BỘ, TÀI KHOẢN & PHÂN QUYỀN RBAC (5 BẢNG)
-- ============================================================================

-- 9. Bảng CanBo (Nhóm 2)
CREATE TABLE CanBo (
    CanBoID INT IDENTITY(1,1) PRIMARY KEY,
    MaCanBo VARCHAR(20) NOT NULL UNIQUE,
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    SoDienThoai VARCHAR(15),
    PhongBanID INT NOT NULL,
    ChucVu NVARCHAR(50),
    TrangThai NVARCHAR(50),
    CONSTRAINT FK_CanBo_PhongBan FOREIGN KEY (PhongBanID) REFERENCES PhongBan(PhongBanID)
);

-- 10. Bảng TaiKhoan (Nhóm 2 - Bổ sung CHECK loại trừ lẫn nhau Thí sinh / Cán bộ)
CREATE TABLE TaiKhoan (
    TaiKhoanID INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhauHash VARCHAR(255) NOT NULL,
    LoaiTaiKhoan NVARCHAR(20) NOT NULL,
    CanBoID INT NULL,
    ThiSinhID INT NULL,
    VaiTroID INT NOT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThaiKhoa BIT NOT NULL DEFAULT 0,

    CONSTRAINT CK_TaiKhoan_Loai CHECK (
        (LoaiTaiKhoan = N'ThiSinh' AND ThiSinhID IS NOT NULL AND CanBoID IS NULL) OR
        (LoaiTaiKhoan = N'CanBo' AND CanBoID IS NOT NULL AND ThiSinhID IS NULL)
    ),
    CONSTRAINT FK_TaiKhoan_CanBo FOREIGN KEY (CanBoID) REFERENCES CanBo(CanBoID),
    CONSTRAINT FK_TaiKhoan_ThiSinh FOREIGN KEY (ThiSinhID) REFERENCES ThiSinh(ThiSinhID),
    CONSTRAINT FK_TaiKhoan_VaiTro FOREIGN KEY (VaiTroID) REFERENCES VaiTro(VaiTroID)
);

-- 11. Bảng PhanQuyenChucNang (Nhóm 2)
CREATE TABLE PhanQuyenChucNang (
    PhanQuyenID INT IDENTITY(1,1) PRIMARY KEY,
    VaiTroID INT NOT NULL,
    TenManHinhFunction VARCHAR(100) NOT NULL,
    QuyenXem BIT NOT NULL DEFAULT 0,
    QuyenThem BIT NOT NULL DEFAULT 0,
    QuyenSua BIT NOT NULL DEFAULT 0,
    QuyenXoa BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_PhanQuyen_VaiTro FOREIGN KEY (VaiTroID) REFERENCES VaiTro(VaiTroID),
    CONSTRAINT UQ_VaiTro_Function UNIQUE (VaiTroID, TenManHinhFunction)
);

-- 12. Bảng NhatKyHeThong - Audit Log (Nhóm 2)
CREATE TABLE NhatKyHeThong (
    LogID BIGINT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoanID INT NULL,
    HanhDong NVARCHAR(100) NOT NULL,
    BangTienHanh VARCHAR(100) NOT NULL,
    GiaTriCu NVARCHAR(MAX),
    GiaTriMoi NVARCHAR(MAX),
    ThoiGianThucHien DATETIME NOT NULL DEFAULT GETDATE(),
    DiaChiIP VARCHAR(45),

    CONSTRAINT FK_Log_TaiKhoan FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(TaiKhoanID)
);
GO

-- ============================================================================
-- TẦNG 3: NGHIỆP VỤ LÕI TUYỂN SINH, NGUYỆN VỌNG, MINH CHỨNG & LỆ PHÍ (4 BẢNG)
-- ============================================================================

-- 13. Bảng HoSoTuyenSinh (Nhóm 1 - Bổ sung vết thẩm định & phản hồi duyệt)
CREATE TABLE HoSoTuyenSinh (
    HoSoID INT IDENTITY(1,1) PRIMARY KEY,
    MaHoSo VARCHAR(50) NOT NULL UNIQUE,
    ThiSinhID INT NOT NULL,
    DotTuyenSinhID INT NOT NULL,
    NgayNopHoSo DATETIME NOT NULL DEFAULT GETDATE(),
    KieuNopHoSo NVARCHAR(50),
    TrangThaiHoSoID INT NOT NULL,
    CanBoDuyetID INT NULL,
    NgayDuyet DATETIME NULL,
    NoiDungPhanHoi NVARCHAR(500) NULL,
    GhiChu NVARCHAR(255),

    CONSTRAINT FK_HoSo_ThiSinh FOREIGN KEY (ThiSinhID) REFERENCES ThiSinh(ThiSinhID),
    CONSTRAINT FK_HoSo_DotTuyenSinh FOREIGN KEY (DotTuyenSinhID) REFERENCES DotTuyenSinh(DotTuyenSinhID),
    CONSTRAINT FK_HoSo_TrangThai FOREIGN KEY (TrangThaiHoSoID) REFERENCES TrangThaiHoSo(TrangThaiHoSoID),
    CONSTRAINT FK_HoSo_CanBoDuyet FOREIGN KEY (CanBoDuyetID) REFERENCES CanBo(CanBoID)
);

-- 14. Bảng NguyenVongDangKy (Nhóm 1)
CREATE TABLE NguyenVongDangKy (
    NguyenVongID INT IDENTITY(1,1) PRIMARY KEY,
    HoSoID INT NOT NULL,
    NganhID INT NOT NULL,
    ToHopID INT NOT NULL,
    ThuTuNguyenVong INT NOT NULL,
    TrangThaiNguyenVong NVARCHAR(50),

    CONSTRAINT CK_ThuTuNguyenVong CHECK (ThuTuNguyenVong IN (1, 2, 3)),
    CONSTRAINT UQ_HoSo_ThuTuNV UNIQUE (HoSoID, ThuTuNguyenVong),
    CONSTRAINT UQ_HoSo_Nganh UNIQUE (HoSoID, NganhID),
    CONSTRAINT FK_NV_HoSo FOREIGN KEY (HoSoID) REFERENCES HoSoTuyenSinh(HoSoID),
    CONSTRAINT FK_NV_Nganh FOREIGN KEY (NganhID) REFERENCES NganhDaoTao(NganhID),
    CONSTRAINT FK_NV_ToHop FOREIGN KEY (ToHopID) REFERENCES ToHopXetTuyen(ToHopID)
);

-- 15. Bảng BangCapDiemSo (Nhóm 1 - Bổ sung đủ file minh chứng CCCD/Bằng & CHECK điểm)
CREATE TABLE BangCapDiemSo (
    BangCapID INT IDENTITY(1,1) PRIMARY KEY,
    HoSoID INT NOT NULL,
    LoaiBangCap NVARCHAR(100),
    DiemTBMMon1 DECIMAL(4,2) CHECK (DiemTBMMon1 BETWEEN 0 AND 10),
    DiemTBMMon2 DECIMAL(4,2) CHECK (DiemTBMMon2 BETWEEN 0 AND 10),
    DiemTBMMon3 DECIMAL(4,2) CHECK (DiemTBMMon3 BETWEEN 0 AND 10),
    DiemTrungBinhCong DECIMAL(4,2) CHECK (DiemTrungBinhCong BETWEEN 0 AND 10),
    FileHocBaURL VARCHAR(255),
    FileCCCDMatTruocURL VARCHAR(255),
    FileCCCDMatSauURL VARCHAR(255),
    FileBangTotNghiepURL VARCHAR(255),

    CONSTRAINT FK_BangCap_HoSo FOREIGN KEY (HoSoID) REFERENCES HoSoTuyenSinh(HoSoID)
);

-- 16. Bảng LePhiTuyenSinh (Nhóm 1)
CREATE TABLE LePhiTuyenSinh (
    LePhiID INT IDENTITY(1,1) PRIMARY KEY,
    HoSoID INT NOT NULL,
    SoTien DECIMAL(18,2) NOT NULL CHECK (SoTien >= 0),
    PhuongThucThanhToan NVARCHAR(50),
    MaGiaoDich VARCHAR(100),
    TrangThaiThanhToan NVARCHAR(50),
    NgayThanhToan DATETIME,

    CONSTRAINT FK_LePhi_HoSo FOREIGN KEY (HoSoID) REFERENCES HoSoTuyenSinh(HoSoID)
);
GO

-- ============================================================================
-- TẦNG 4: TRỢ LÝ TƯ VẤN AI, NLP & KHUNG BẢNG CHỜ ONTOLOGY / RAG (5 BẢNG)
-- ============================================================================

-- 17. Bảng HoiThoaiChat (Nhóm 3)
CREATE TABLE HoiThoaiChat (
    HoiThoaiID INT IDENTITY(1,1) PRIMARY KEY,
    MaPhien VARCHAR(50) NOT NULL UNIQUE,
    ThiSinhID INT NULL,
    NgayBatDau DATETIME NOT NULL DEFAULT GETDATE(),
    KenhTuVan NVARCHAR(50) DEFAULT N'Web',
    DanhGiaHaiLong INT NULL CHECK (DanhGiaHaiLong BETWEEN 1 AND 5),

    CONSTRAINT FK_HoiThoai_ThiSinh FOREIGN KEY (ThiSinhID) REFERENCES ThiSinh(ThiSinhID)
);

-- 18. Bảng TinNhanChiTiet (Nhóm 3)
CREATE TABLE TinNhanChiTiet (
    TinNhanID INT IDENTITY(1,1) PRIMARY KEY,
    HoiThoaiID INT NOT NULL,
    NguoiGui NVARCHAR(20) NOT NULL,
    NoiDungCauHoi NVARCHAR(MAX),
    NoiDungTraLoi NVARCHAR(MAX),
    ThoiGianGui DATETIME NOT NULL DEFAULT GETDATE(),
    NhanNLPID INT NULL,
    DoTinCaiNLP FLOAT NULL CHECK (DoTinCaiNLP BETWEEN 0.0 AND 1.0),

    CONSTRAINT FK_TinNhan_HoiThoai FOREIGN KEY (HoiThoaiID) REFERENCES HoiThoaiChat(HoiThoaiID),
    CONSTRAINT FK_TinNhan_NhanNLP FOREIGN KEY (NhanNLPID) REFERENCES NhanPhanLoaiNLP(NhanNLPID)
);

-- 19. Bảng TriThucOntology (Nhóm 3 - Bảng chờ Mức 2)
CREATE TABLE TriThucOntology (
    TriThucID INT IDENTITY(1,1) PRIMARY KEY,
    ThucTheRoot NVARCHAR(100) NOT NULL,
    QuanHe NVARCHAR(100) NOT NULL,
    ThucTheTarget NVARCHAR(100) NOT NULL,
    DieuKhoanQuyCheRef NVARCHAR(255),
    NgayCapNhat DATETIME NOT NULL DEFAULT GETDATE()
);

-- 20. Bảng TaiLieuRAG_VectorMeta (Nhóm 3 - Bảng chờ Mức 2)
CREATE TABLE TaiLieuRAG_VectorMeta (
    TaiLieuID INT IDENTITY(1,1) PRIMARY KEY,
    TenTaiLieu NVARCHAR(255) NOT NULL,
    ChunkID VARCHAR(50) NOT NULL,
    NoiDungText NVARCHAR(MAX) NOT NULL,
    VectorIDInChroma VARCHAR(100) NOT NULL UNIQUE,
    NgayIndexing DATETIME NOT NULL DEFAULT GETDATE()
);

-- 21. Bảng LichSuDanhGiaAI (Nhóm 3 - Bảng chờ Mức 2)
CREATE TABLE LichSuDanhGiaAI (
    DanhGiaID INT IDENTITY(1,1) PRIMARY KEY,
    TinNhanID INT NOT NULL,
    CanBoID INT NULL,
    TrangThaiPhanHoi NVARCHAR(50) NOT NULL,
    CauTraLoiHieuChinh NVARCHAR(MAX),
    LoiAoGiac BIT NOT NULL DEFAULT 0,
    NgayDanhGia DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_DanhGia_TinNhan FOREIGN KEY (TinNhanID) REFERENCES TinNhanChiTiet(TinNhanID),
    CONSTRAINT FK_DanhGia_CanBo FOREIGN KEY (CanBoID) REFERENCES CanBo(CanBoID)
);
GO

-- ============================================================================
-- TẦNG 5: TẠO NON-CLUSTERED INDEX TỐI ƯU KHÓA NGOẠI & TRA CỨU (ĐÃ LOẠI TRÙNG)
-- ============================================================================

-- Nhóm 1
CREATE INDEX IX_HoSo_ThiSinhID ON HoSoTuyenSinh(ThiSinhID);
CREATE INDEX IX_HoSo_DotTuyenSinhID ON HoSoTuyenSinh(DotTuyenSinhID);
CREATE INDEX IX_HoSo_TrangThaiHoSoID ON HoSoTuyenSinh(TrangThaiHoSoID);
CREATE INDEX IX_HoSo_CanBoDuyetID ON HoSoTuyenSinh(CanBoDuyetID);
CREATE INDEX IX_NguyenVong_NganhID ON NguyenVongDangKy(NganhID);
CREATE INDEX IX_NguyenVong_HoSoID ON NguyenVongDangKy(HoSoID);
CREATE INDEX IX_BangCap_HoSoID ON BangCapDiemSo(HoSoID);
CREATE INDEX IX_LePhi_HoSoID ON LePhiTuyenSinh(HoSoID);

-- Nhóm 2
CREATE INDEX IX_TaiKhoan_ThiSinhID ON TaiKhoan(ThiSinhID);
CREATE INDEX IX_TaiKhoan_CanBoID ON TaiKhoan(CanBoID);
CREATE INDEX IX_Log_TaiKhoanID ON NhatKyHeThong(TaiKhoanID);
CREATE INDEX IX_Log_ThoiGian ON NhatKyHeThong(ThoiGianThucHien);

-- Nhóm 3
CREATE INDEX IX_TinNhan_HoiThoaiID ON TinNhanChiTiet(HoiThoaiID);
CREATE INDEX IX_TinNhan_NhanNLPID ON TinNhanChiTiet(NhanNLPID);
CREATE INDEX IX_Ontology_Root_Target ON TriThucOntology(ThucTheRoot, ThucTheTarget);
CREATE INDEX IX_LichSuDanhGia_TinNhanID ON LichSuDanhGiaAI(TinNhanID);
GO

-- Kiểm tra nhanh tổng số bảng đã tạo (Phải trả về đúng 21)
SELECT COUNT(*) AS TongSoBangDaTao FROM sys.tables;
GO

-- Bổ sung các cột còn thiếu vào bảng LichSuDanhGiaAI 08.12.2026
IF COL_LENGTH('LichSuDanhGiaAI', 'NhanDuDoanID') IS NULL
    ALTER TABLE LichSuDanhGiaAI ADD NhanDuDoanID INT NULL;

IF COL_LENGTH('LichSuDanhGiaAI', 'NhanThucTeID') IS NULL
    ALTER TABLE LichSuDanhGiaAI ADD NhanThucTeID INT NULL;

IF COL_LENGTH('LichSuDanhGiaAI', 'KetQuaDungSai') IS NULL
    ALTER TABLE LichSuDanhGiaAI ADD KetQuaDungSai BIT NULL;

IF COL_LENGTH('LichSuDanhGiaAI', 'GhiChu') IS NULL
    ALTER TABLE LichSuDanhGiaAI ADD GhiChu NVARCHAR(500) NULL;
GO