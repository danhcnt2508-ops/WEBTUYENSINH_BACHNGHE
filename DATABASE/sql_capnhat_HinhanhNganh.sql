USE WEBTUYENSINH_BACHNGHE;
GO

-- ============================================================================
-- CẬP NHẬT HÌNH ẢNH ĐẠI DIỆN CHO TOÀN BỘ 49 NGÀNH ĐÀO TẠO (6 NHÓM NGÀNH)
-- ============================================================================

-- 7.1. Nhóm ngành Cơ khí - Ô tô (7 ngành)
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cat_got_kim_loai_cd.jpg' WHERE MaNganh = '6520201' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cat_got_kim_loai_tc.jpg' WHERE MaNganh = '5520201' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_ky_thuat_co_khi_tc.jpg' WHERE MaNganh = '5510201' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_o_to_cd.jpg' WHERE MaNganh = '6510216' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/bao_tri_va_sua_chua_o_to_tc.jpg' WHERE MaNganh = '5520208' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/han_tc.jpg' WHERE MaNganh = '5520203' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_ky_thuat_nhiet_tc.jpg' WHERE MaNganh = '5510206' AND TrinhDoDaoTao = N'Trung cấp';

-- 7.2. Nhóm ngành Kỹ thuật điện - Tự động hóa (13 ngành)
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/dien_tu_cong_nghiep_cd.jpg' WHERE MaNganh = '6520225' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/dien_tu_cong_nghiep_tc.jpg' WHERE MaNganh = '5520225' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_ky_thuat_dien_tu_truyen_thong_tc.jpg' WHERE MaNganh = '5510302' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_ky_thuat_dieu_khien_tu_dong_tc.jpg' WHERE MaNganh = '5510303' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_ky_thuat_co_dien_tu_tc.jpg' WHERE MaNganh = '5510203' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/dien_cong_nghiep_cd.jpg' WHERE MaNganh = '6520227' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/dien_cong_nghiep_tc.jpg' WHERE MaNganh = '5520227' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_ky_thuat_dien_dien_tu_tc.jpg' WHERE MaNganh = '5510301' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ky_thuat_may_lanh_va_dieu_hoa_khong_khi_cd.jpg' WHERE MaNganh = '6520205' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ky_thuat_may_lanh_va_dieu_hoa_khong_khi_tc.jpg' WHERE MaNganh = '5520205' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ky_thuat_lap_dat_dien_va_dieu_khien_trong_cong_nghiep_tc.jpg' WHERE MaNganh = '5520226' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_ly_toa_nha_tc.jpg' WHERE MaNganh = '5580212' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/dien_nuoc_tc.jpg' WHERE MaNganh = '5520228' AND TrinhDoDaoTao = N'Trung cấp';

-- 7.3. Nhóm ngành Công nghệ thông tin (7 ngành)
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_tri_mang_may_tinh_cd.jpg' WHERE MaNganh = '6480209' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/cong_nghe_thong_tin_udpm_tc.jpg' WHERE MaNganh = '5480202' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tin_hoc_ung_dung_tc.jpg' WHERE MaNganh = '5480205' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/thiet_ke_trang_web_cd.jpg' WHERE MaNganh = '6480211' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/thiet_ke_do_hoa_tc.jpg' WHERE MaNganh = '5210402' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ky_thuat_sua_chua_lap_rap_may_tinh_cd.jpg' WHERE MaNganh = '6480207' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ky_thuat_sua_chua_lap_rap_may_tinh_tc.jpg' WHERE MaNganh = '5480207' AND TrinhDoDaoTao = N'Trung cấp';

-- 7.4. Nhóm ngành Kinh tế - Quản trị (9 ngành)
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ke_toan_doanh_nghiep_cd.jpg' WHERE MaNganh = '6340302' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ke_toan_doanh_nghiep_tc.jpg' WHERE MaNganh = '5340302' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/ke_toan_xay_dung_tc.jpg' WHERE MaNganh = '5340303' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tai_chinh_ngan_hang_tc.jpg' WHERE MaNganh = '5340201' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_tri_kinh_doanh_tc.jpg' WHERE MaNganh = '5340101' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/kinh_doanh_thuong_mai_va_dich_vu_tc.jpg' WHERE MaNganh = '5340103' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/kinh_doanh_xuat_nhap_khau_tc.jpg' WHERE MaNganh = '5340110' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/logistics_cd.jpg' WHERE MaNganh = '6510605' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/logistics_tc.jpg' WHERE MaNganh = '5510605' AND TrinhDoDaoTao = N'Trung cấp';

-- 7.5. Nhóm ngành Du lịch - Thẩm mỹ - Thời trang (9 ngành)
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/huong_dan_du_lich_cd.jpg' WHERE MaNganh = '6810103' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/huong_dan_du_lich_tc.jpg' WHERE MaNganh = '5810103' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_tri_du_lich_mice_tc.jpg' WHERE MaNganh = '5810104' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_tri_nha_hang_cd.jpg' WHERE MaNganh = '6810206' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/nghiep_vu_nha_hang_tc.jpg' WHERE MaNganh = '5810206' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_tri_khach_san_cd.jpg' WHERE MaNganh = '6810201' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/quan_tri_khach_san_tc.jpg' WHERE MaNganh = '5810201' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tao_mau_va_cham_soc_sac_dep_tc.jpg' WHERE MaNganh = '5810402' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/may_thoi_trang_tc.jpg' WHERE MaNganh = '5540205' AND TrinhDoDaoTao = N'Trung cấp';

-- 7.6. Nhóm ngành Ngôn ngữ (4 ngành)
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tieng_anh_cd.jpg' WHERE MaNganh = '6220201' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tieng_anh_tc.jpg' WHERE MaNganh = '5220201' AND TrinhDoDaoTao = N'Trung cấp';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tieng_trung_quoc_cd.jpg' WHERE MaNganh = '6220204' AND TrinhDoDaoTao = N'Cao đẳng';
UPDATE NganhDaoTao SET HinhAnhNganh = '/Content/Images/Nganh/tieng_trung_quoc_tc.jpg' WHERE MaNganh = '5220204' AND TrinhDoDaoTao = N'Trung cấp';

-- Phòng hờ: Nếu mã ngành trong DB của bạn dùng chung 1 mã hoặc có chút khác biệt, 
-- câu lệnh dưới đây đảm bảo 100% các dòng đều được cập nhật chuẩn theo TenNganh + TrinhDoDaoTao:
UPDATE NganhDaoTao
SET HinhAnhNganh = CASE
    WHEN TenNganh LIKE N'%Cắt gọt kim loại%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/cat_got_kim_loai_cd.jpg'
    WHEN TenNganh LIKE N'%Cắt gọt kim loại%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/cat_got_kim_loai_tc.jpg'
    WHEN TenNganh LIKE N'%Công nghệ kỹ thuật cơ khí%' THEN '/Content/Images/Nganh/cong_nghe_ky_thuat_co_khi_tc.jpg'
    WHEN TenNganh LIKE N'%Công nghệ ô tô%' THEN '/Content/Images/Nganh/cong_nghe_o_to_cd.jpg'
    WHEN TenNganh LIKE N'%Bảo trì và sửa chữa%' THEN '/Content/Images/Nganh/bao_tri_va_sua_chua_o_to_tc.jpg'
    WHEN TenNganh = N'Hàn' THEN '/Content/Images/Nganh/han_tc.jpg'
    WHEN TenNganh LIKE N'%Công nghệ kỹ thuật nhiệt%' THEN '/Content/Images/Nganh/cong_nghe_ky_thuat_nhiet_tc.jpg'
    WHEN TenNganh LIKE N'%Điện tử công nghiệp%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/dien_tu_cong_nghiep_cd.jpg'
    WHEN TenNganh LIKE N'%Điện tử công nghiệp%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/dien_tu_cong_nghiep_tc.jpg'
    WHEN TenNganh LIKE N'%điện tử truyền thông%' THEN '/Content/Images/Nganh/cong_nghe_ky_thuat_dien_tu_truyen_thong_tc.jpg'
    WHEN TenNganh LIKE N'%điều khiển Tự động%' THEN '/Content/Images/Nganh/cong_nghe_ky_thuat_dieu_khien_tu_dong_tc.jpg'
    WHEN TenNganh LIKE N'%cơ điện tử%' THEN '/Content/Images/Nganh/cong_nghe_ky_thuat_co_dien_tu_tc.jpg'
    WHEN TenNganh LIKE N'%Điện công nghiệp%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/dien_cong_nghiep_cd.jpg'
    WHEN TenNganh LIKE N'%Điện công nghiệp%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/dien_cong_nghiep_tc.jpg'
    WHEN TenNganh LIKE N'%điện, điện tử%' THEN '/Content/Images/Nganh/cong_nghe_ky_thuat_dien_dien_tu_tc.jpg'
    WHEN TenNganh LIKE N'%máy lạnh%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/ky_thuat_may_lanh_va_dieu_hoa_khong_khi_cd.jpg'
    WHEN TenNganh LIKE N'%máy lạnh%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/ky_thuat_may_lanh_va_dieu_hoa_khong_khi_tc.jpg'
    WHEN TenNganh LIKE N'%lắp đặt điện%' THEN '/Content/Images/Nganh/ky_thuat_lap_dat_dien_va_dieu_khien_trong_cong_nghiep_tc.jpg'
    WHEN TenNganh LIKE N'%Quản lý tòa nhà%' THEN '/Content/Images/Nganh/quan_ly_toa_nha_tc.jpg'
    WHEN TenNganh LIKE N'%Điện - Nước%' THEN '/Content/Images/Nganh/dien_nuoc_tc.jpg'
    WHEN TenNganh LIKE N'%Quản trị mạng%' THEN '/Content/Images/Nganh/quan_tri_mang_may_tinh_cd.jpg'
    WHEN TenNganh LIKE N'%Ứng dụng phần mềm%' THEN '/Content/Images/Nganh/cong_nghe_thong_tin_udpm_tc.jpg'
    WHEN TenNganh LIKE N'%Tin học ứng dụng%' THEN '/Content/Images/Nganh/tin_hoc_ung_dung_tc.jpg'
    WHEN TenNganh LIKE N'%Thiết kế trang web%' THEN '/Content/Images/Nganh/thiet_ke_trang_web_cd.jpg'
    WHEN TenNganh LIKE N'%Thiết kế đồ họa%' THEN '/Content/Images/Nganh/thiet_ke_do_hoa_tc.jpg'
    WHEN TenNganh LIKE N'%sửa chữa, lắp ráp%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/ky_thuat_sua_chua_lap_rap_may_tinh_cd.jpg'
    WHEN TenNganh LIKE N'%sửa chữa, lắp ráp%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/ky_thuat_sua_chua_lap_rap_may_tinh_tc.jpg'
    WHEN TenNganh LIKE N'%Kế toán doanh nghiệp%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/ke_toan_doanh_nghiep_cd.jpg'
    WHEN TenNganh LIKE N'%Kế toán doanh nghiệp%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/ke_toan_doanh_nghiep_tc.jpg'
    WHEN TenNganh LIKE N'%Kế toán xây dựng%' THEN '/Content/Images/Nganh/ke_toan_xay_dung_tc.jpg'
    WHEN TenNganh LIKE N'%Tài chính%' THEN '/Content/Images/Nganh/tai_chinh_ngan_hang_tc.jpg'
    WHEN TenNganh LIKE N'%Quản trị kinh doanh%' THEN '/Content/Images/Nganh/quan_tri_kinh_doanh_tc.jpg'
    WHEN TenNganh LIKE N'%thương mại và dịch vụ%' THEN '/Content/Images/Nganh/kinh_doanh_thuong_mai_va_dich_vu_tc.jpg'
    WHEN TenNganh LIKE N'%xuất nhập khẩu%' THEN '/Content/Images/Nganh/kinh_doanh_xuat_nhap_khau_tc.jpg'
    WHEN TenNganh LIKE N'%Logistics%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/logistics_cd.jpg'
    WHEN TenNganh LIKE N'%Logistics%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/logistics_tc.jpg'
    WHEN TenNganh LIKE N'%Hướng dẫn du lịch%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/huong_dan_du_lich_cd.jpg'
    WHEN TenNganh LIKE N'%Hướng dẫn du lịch%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/huong_dan_du_lich_tc.jpg'
    WHEN TenNganh LIKE N'%du lịch MICE%' THEN '/Content/Images/Nganh/quan_tri_du_lich_mice_tc.jpg'
    WHEN TenNganh LIKE N'%Quản trị nhà hàng%' THEN '/Content/Images/Nganh/quan_tri_nha_hang_cd.jpg'
    WHEN TenNganh LIKE N'%Nghiệp vụ nhà hàng%' THEN '/Content/Images/Nganh/nghiep_vu_nha_hang_tc.jpg'
    WHEN TenNganh LIKE N'%Quản trị khách sạn%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/quan_tri_khach_san_cd.jpg'
    WHEN TenNganh LIKE N'%Quản trị khách sạn%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/quan_tri_khach_san_tc.jpg'
    WHEN TenNganh LIKE N'%chăm sóc sắc đẹp%' THEN '/Content/Images/Nganh/tao_mau_va_cham_soc_sac_dep_tc.jpg'
    WHEN TenNganh LIKE N'%May thời trang%' THEN '/Content/Images/Nganh/may_thoi_trang_tc.jpg'
    WHEN TenNganh LIKE N'%Tiếng Anh%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/tieng_anh_cd.jpg'
    WHEN TenNganh LIKE N'%Tiếng Anh%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/tieng_anh_tc.jpg'
    WHEN TenNganh LIKE N'%Tiếng Trung Quốc%' AND TrinhDoDaoTao = N'Cao đẳng' THEN '/Content/Images/Nganh/tieng_trung_quoc_cd.jpg'
    WHEN TenNganh LIKE N'%Tiếng Trung Quốc%' AND TrinhDoDaoTao = N'Trung cấp' THEN '/Content/Images/Nganh/tieng_trung_quoc_tc.jpg'
    ELSE '/Content/Images/Nganh/default_nganh.jpg'
END;
GO

-- Kiểm tra lại toàn bộ 49 dòng sau khi cập nhật
SELECT NganhID, MaNganh, TenNganh, TrinhDoDaoTao, HinhAnhNganh FROM NganhDaoTao;
GO