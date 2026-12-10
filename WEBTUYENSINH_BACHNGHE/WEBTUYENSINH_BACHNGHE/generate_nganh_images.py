import os
import textwrap
from PIL import Image, ImageDraw, ImageFont

# Đường dẫn thư mục lưu ảnh trong dự án ASP.NET MVC 5
OUTPUT_DIR = os.path.join("Content", "Images", "Nganh")
os.makedirs(OUTPUT_DIR, exist_ok=True)

WIDTH, HEIGHT = 800, 450

# Bảng phối màu hiện đại (Gradient từ trái trên xuống phải dưới) cho 6 nhóm ngành
GROUP_THEMES = {
    "CO_KHI": {
        "label": "NHÓM NGÀNH CƠ KHÍ - Ô TÔ",
        "c1": (194, 65, 12),    # Cam cháy đậm
        "c2": (249, 115, 22),   # Cam sáng
        "badge": (254, 215, 170)
    },
    "DIEN_TDH": {
        "label": "KỸ THUẬT ĐIỆN - TỰ ĐỘNG HÓA",
        "c1": (3, 105, 161),    # Xanh dương kỹ thuật
        "c2": (14, 165, 233),   # Xanh cyan
        "badge": (186, 230, 253)
    },
    "CNTT": {
        "label": "NHÓM NGÀNH CÔNG NGHỆ THÔNG TIN",
        "c1": (88, 28, 135),    # Tím công nghệ
        "c2": (147, 51, 234),   # Tím sáng
        "badge": (233, 213, 255)
    },
    "KINH_TE": {
        "label": "NHÓM NGÀNH KINH TẾ - QUẢN TRỊ",
        "c1": (6, 95, 70),      # Xanh lục bảo đậm
        "c2": (16, 185, 129),   # Xanh lá hiện đại
        "badge": (167, 243, 208)
    },
    "DU_LICH": {
        "label": "DU LỊCH - THẨM MỸ - THỜI TRANG",
        "c1": (157, 23, 77),    # Hồng ruby đậm
        "c2": (236, 72, 153),   # Hồng tươi
        "badge": (251, 207, 232)
    },
    "NGON_NGU": {
        "label": "NHÓM NGÀNH NGÔN NGỮ",
        "c1": (146, 64, 14),    # Vàng hổ phách đậm
        "c2": (217, 119, 6),    # Vàng nghệ
        "badge": (253, 230, 138)
    },
    "DEFAULT": {
        "label": "TRƯỜNG CAO ĐẲNG BÁCH NGHỆ TP.HCM",
        "c1": (30, 58, 138),
        "c2": (59, 130, 246),
        "badge": (219, 234, 254)
    }
}

# Danh sách đầy đủ 49 ngành + 1 ảnh mặc định (filename, ten_nganh, trinh_do, group_key)
NGANH_LIST = [
    # 7.1. Cơ khí - Ô tô (7)
    ("cat_got_kim_loai_cd.jpg", "Cắt gọt kim loại", "Cao đẳng", "CO_KHI"),
    ("cat_got_kim_loai_tc.jpg", "Cắt gọt kim loại", "Trung cấp", "CO_KHI"),
    ("cong_nghe_ky_thuat_co_khi_tc.jpg", "Công nghệ kỹ thuật cơ khí", "Trung cấp", "CO_KHI"),
    ("cong_nghe_o_to_cd.jpg", "Công nghệ ô tô", "Cao đẳng", "CO_KHI"),
    ("bao_tri_va_sua_chua_o_to_tc.jpg", "Bảo trì và sửa chữa Ô tô", "Trung cấp", "CO_KHI"),
    ("han_tc.jpg", "Hàn", "Trung cấp", "CO_KHI"),
    ("cong_nghe_ky_thuat_nhiet_tc.jpg", "Công nghệ kỹ thuật nhiệt", "Trung cấp", "CO_KHI"),

    # 7.2. Kỹ thuật điện - Tự động hóa (13)
    ("dien_tu_cong_nghiep_cd.jpg", "Điện tử công nghiệp", "Cao đẳng", "DIEN_TDH"),
    ("dien_tu_cong_nghiep_tc.jpg", "Điện tử công nghiệp", "Trung cấp", "DIEN_TDH"),
    ("cong_nghe_ky_thuat_dien_tu_truyen_thong_tc.jpg", "Công nghệ kỹ thuật điện tử truyền thông", "Trung cấp", "DIEN_TDH"),
    ("cong_nghe_ky_thuat_dieu_khien_tu_dong_tc.jpg", "Công nghệ kỹ thuật điều khiển Tự động", "Trung cấp", "DIEN_TDH"),
    ("cong_nghe_ky_thuat_co_dien_tu_tc.jpg", "Công nghệ kỹ thuật cơ điện tử", "Trung cấp", "DIEN_TDH"),
    ("dien_cong_nghiep_cd.jpg", "Điện công nghiệp", "Cao đẳng", "DIEN_TDH"),
    ("dien_cong_nghiep_tc.jpg", "Điện công nghiệp", "Trung cấp", "DIEN_TDH"),
    ("cong_nghe_ky_thuat_dien_dien_tu_tc.jpg", "Công nghệ kỹ thuật điện, điện tử", "Trung cấp", "DIEN_TDH"),
    ("ky_thuat_may_lanh_va_dieu_hoa_khong_khi_cd.jpg", "Kỹ thuật máy lạnh và điều hòa không khí", "Cao đẳng", "DIEN_TDH"),
    ("ky_thuat_may_lanh_va_dieu_hoa_khong_khi_tc.jpg", "Kỹ thuật máy lạnh và điều hòa không khí", "Trung cấp", "DIEN_TDH"),
    ("ky_thuat_lap_dat_dien_va_dieu_khien_trong_cong_nghiep_tc.jpg", "Kỹ thuật lắp đặt điện và điều khiển trong công nghiệp", "Trung cấp", "DIEN_TDH"),
    ("quan_ly_toa_nha_tc.jpg", "Quản lý tòa nhà", "Trung cấp", "DIEN_TDH"),
    ("dien_nuoc_tc.jpg", "Điện - Nước", "Trung cấp", "DIEN_TDH"),

    # 7.3. Công nghệ thông tin (7)
    ("quan_tri_mang_may_tinh_cd.jpg", "Quản trị mạng máy tính", "Cao đẳng", "CNTT"),
    ("cong_nghe_thong_tin_udpm_tc.jpg", "Công nghệ thông tin (Ứng dụng phần mềm)", "Trung cấp", "CNTT"),
    ("tin_hoc_ung_dung_tc.jpg", "Tin học ứng dụng", "Trung cấp", "CNTT"),
    ("thiet_ke_trang_web_cd.jpg", "Thiết kế trang web", "Cao đẳng", "CNTT"),
    ("thiet_ke_do_hoa_tc.jpg", "Thiết kế đồ họa", "Trung cấp", "CNTT"),
    ("ky_thuat_sua_chua_lap_rap_may_tinh_cd.jpg", "Kỹ thuật sửa chữa, lắp ráp máy tính", "Cao đẳng", "CNTT"),
    ("ky_thuat_sua_chua_lap_rap_may_tinh_tc.jpg", "Kỹ thuật sửa chữa, lắp ráp máy tính", "Trung cấp", "CNTT"),

    # 7.4. Kinh tế - Quản trị (9)
    ("ke_toan_doanh_nghiep_cd.jpg", "Kế toán doanh nghiệp", "Cao đẳng", "KINH_TE"),
    ("ke_toan_doanh_nghiep_tc.jpg", "Kế toán doanh nghiệp", "Trung cấp", "KINH_TE"),
    ("ke_toan_xay_dung_tc.jpg", "Kế toán xây dựng", "Trung cấp", "KINH_TE"),
    ("tai_chinh_ngan_hang_tc.jpg", "Tài chính - Ngân hàng", "Trung cấp", "KINH_TE"),
    ("quan_tri_kinh_doanh_tc.jpg", "Quản trị kinh doanh", "Trung cấp", "KINH_TE"),
    ("kinh_doanh_thuong_mai_va_dich_vu_tc.jpg", "Kinh doanh thương mại và dịch vụ", "Trung cấp", "KINH_TE"),
    ("kinh_doanh_xuat_nhap_khau_tc.jpg", "Kinh doanh xuất nhập khẩu", "Trung cấp", "KINH_TE"),
    ("logistics_cd.jpg", "Logistics", "Cao đẳng", "KINH_TE"),
    ("logistics_tc.jpg", "Logistics", "Trung cấp", "KINH_TE"),

    # 7.5. Du lịch - Thẩm mỹ - Thời trang (9)
    ("huong_dan_du_lich_cd.jpg", "Hướng dẫn du lịch", "Cao đẳng", "DU_LICH"),
    ("huong_dan_du_lich_tc.jpg", "Hướng dẫn du lịch", "Trung cấp", "DU_LICH"),
    ("quan_tri_du_lich_mice_tc.jpg", "Quản trị du lịch MICE", "Trung cấp", "DU_LICH"),
    ("quan_tri_nha_hang_cd.jpg", "Quản trị nhà hàng", "Cao đẳng", "DU_LICH"),
    ("nghiep_vu_nha_hang_tc.jpg", "Nghiệp vụ nhà hàng", "Trung cấp", "DU_LICH"),
    ("quan_tri_khach_san_cd.jpg", "Quản trị khách sạn", "Cao đẳng", "DU_LICH"),
    ("quan_tri_khach_san_tc.jpg", "Quản trị khách sạn", "Trung cấp", "DU_LICH"),
    ("tao_mau_va_cham_soc_sac_dep_tc.jpg", "Tạo mẫu và chăm sóc sắc đẹp", "Trung cấp", "DU_LICH"),
    ("may_thoi_trang_tc.jpg", "May thời trang", "Trung cấp", "DU_LICH"),

    # 7.6. Ngôn ngữ (4)
    ("tieng_anh_cd.jpg", "Tiếng Anh", "Cao đẳng", "NGON_NGU"),
    ("tieng_anh_tc.jpg", "Tiếng Anh", "Trung cấp", "NGON_NGU"),
    ("tieng_trung_quoc_cd.jpg", "Tiếng Trung Quốc", "Cao đẳng", "NGON_NGU"),
    ("tieng_trung_quoc_tc.jpg", "Tiếng Trung Quốc", "Trung cấp", "NGON_NGU"),

    # Ảnh mặc định Fallback (1)
    ("default_nganh.jpg", "Tuyển sinh Chính quy 2026", "Cao đẳng & Trung cấp", "DEFAULT"),
]

def load_font(size: int, bold: bool = False):
    """Nạp font hỗ trợ đầy đủ tiếng Việt trên Windows/Linux."""
    candidates = [
        r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf",
        r"C:\Windows\Fonts\segoeuib.ttf" if bold else r"C:\Windows\Fonts\segoeui.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf" if bold else "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
    ]
    for path in candidates:
        if os.path.exists(path):
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()

def create_gradient(width: int, height: int, c1: tuple, c2: tuple) -> Image.Image:
    base = Image.new("RGB", (width, height), c1)
    draw = ImageDraw.Draw(base)
    for y in range(height):
        ratio = y / float(height)
        r = int(c1[0] * (1 - ratio) + c2[0] * ratio)
        g = int(c1[1] * (1 - ratio) + c2[1] * ratio)
        b = int(c1[2] * (1 - ratio) + c2[2] * ratio)
        draw.line([(0, y), (width, y)], fill=(r, g, b))
    return base

def generate_banner(filename: str, ten_nganh: str, trinh_do: str, group_key: str):
    theme = GROUP_THEMES[group_key]
    img = create_gradient(WIDTH, HEIGHT, theme["c1"], theme["c2"]).convert("RGBA")

    # Vẽ các vòng tròn trang trí bán trong suốt ở góc phải tạo chiều sâu hiện đại
    overlay = Image.new("RGBA", (WIDTH, HEIGHT), (255, 255, 255, 0))
    odraw = ImageDraw.Draw(overlay)
    odraw.ellipse((540, -90, 920, 290), fill=(255, 255, 255, 32))
    odraw.ellipse((610, 180, 940, 510), fill=(255, 255, 255, 22))
    odraw.rectangle((0, HEIGHT - 14, WIDTH, HEIGHT), fill=(255, 255, 255, 190))
    img = Image.alpha_composite(img, overlay).convert("RGB")

    draw = ImageDraw.Draw(img)
    font_school = load_font(20, bold=True)
    font_group = load_font(18, bold=True)
    font_title = load_font(40, bold=True)
    font_badge = load_font(22, bold=True)

    # Dòng tiêu đề trường phía trên
    draw.text((48, 36), "TRƯỜNG CAO ĐẲNG BÁCH NGHỆ TP.HCM", fill=(255, 255, 255), font=font_school)
    draw.text((48, 66), theme["label"], fill=theme["badge"], font=font_group)

    # Đường kẻ phân cách tinh tế
    draw.line([(48, 102), (320, 102)], fill=(255, 255, 255), width=3)

    # Tên ngành đào tạo (tự động xuống dòng gọn đẹp nếu tên dài)
    wrapped_lines = textwrap.wrap(ten_nganh.upper(), width=28)
    y_text = 135 if len(wrapped_lines) <= 2 else 118
    for line in wrapped_lines[:3]:
        draw.text((48, y_text), line, fill=(255, 255, 255), font=font_title)
        y_text += 52

    # Huy hiệu trình độ đào tạo (Cao đẳng / Trung cấp) ở góc dưới trái
    badge_text = f"HỆ CHÍNH QUY • TRÌNH ĐỘ {trinh_do.upper()}"
    bbox = draw.textbbox((0, 0), badge_text, font=font_badge)
    bw = (bbox[2] - bbox[0]) + 44
    bh = (bbox[3] - bbox[1]) + 24
    bx, by = 48, HEIGHT - 88
    draw.rounded_rectangle([bx, by, bx + bw, by + bh], radius=12, fill=(255, 255, 255))
    draw.text((bx + 22, by + 10), badge_text, fill=theme["c1"], font=font_badge)

    save_path = os.path.join(OUTPUT_DIR, filename)
    img.save(save_path, format="JPEG", quality=92)

if __name__ == "__main__":
    for fname, t_nganh, t_do, g_key in NGANH_LIST:
        generate_banner(fname, t_nganh, t_do, g_key)
    print(f"Đã tạo thành công {len(NGANH_LIST)} ảnh banner tại: {os.path.abspath(OUTPUT_DIR)}")