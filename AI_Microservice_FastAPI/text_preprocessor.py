# -*- coding: utf-8 -*-
"""
Module tiền xử lý văn bản đầu vào cho FastAPI Inference.
Đồng bộ 100% quy tắc chuẩn hóa & ẩn danh PII với Notebook 02 (02_preprocess_anonymize.ipynb).
"""

import re
import unicodedata

# Danh sách họ phổ biến tại Việt Nam phục vụ nhận diện chính xác họ tên đầy đủ
VIETNAMESE_SURNAMES = (
    r"Nguyễn|Trần|Lê|Phạm|Huỳnh|Hoàng|Phan|Vũ|Võ|Đặng|Bùi|Đỗ|Hồ|Ngô|Dương|Lý|Trịnh|Đinh|Lâm|Đoàn|Trương|Mai|Tô"
)

# Danh sách địa danh cấp Quận/Huyện/Tỉnh được BẢO VỆ (giữ nguyên ngữ cảnh vùng miền)
# Sắp xếp cụm từ dài trước, ngắn sau để tránh khớp nhầm một phần
WHITELIST_LOCATIONS = [
    "TP. Hồ Chí Minh",
    "TP.HCM",
    "TPHCM",
    "Hồ Chí Minh",
    "Huyện Củ Chi",
    "Củ Chi",
    "Huyện Hóc Môn",
    "Hóc Môn",
    "Quận 12",
    "Quận Gò Vấp",
    "Gò Vấp",
    "Tây Ninh",
    "Long An",
    "Bình Dương",
    "Đồng Nai",
]


def normalize_unicode_nfc(text: str) -> str:
    """Chuẩn hóa chuỗi tiếng Việt về chuẩn Unicode NFC và gom khoảng trắng thừa."""
    if not isinstance(text, str):
        return ""
    text = unicodedata.normalize("NFC", text)
    text = re.sub(r"\s+", " ", text).strip()
    return text


def anonymize_pii(text: str) -> str:
    """
    Ẩn danh hóa 5 nhóm PII nhưng BẢO TOÀN các địa danh cấp Quận/Huyện/Tỉnh trong WHITELIST_LOCATIONS:
    1. [EMAIL]
    2. [CCCD]
    3. [SDT]
    4. [DIA_CHI] (Chỉ che số nhà, tên đường, ấp, khu phố, thôn, tổ, xã/phường/thị trấn)
    5. [TEN]
    """
    wb = r"(?<![\wÀ-ỹ])"
    we = r"(?![\wÀ-ỹ])"

    # Bước 0: Bảo vệ các địa danh trong Whitelist bằng Token tạm thời
    placeholders = {}
    for idx, loc in enumerate(WHITELIST_LOCATIONS):
        pattern = re.compile(rf"{wb}{re.escape(loc)}{we}", re.IGNORECASE)
        token = f"__LOC_SAFE_{idx}__"

        def _save_loc(match):
            placeholders[token] = match.group(0)
            return token

        text = pattern.sub(_save_loc, text)

    # 1. Ẩn danh Email
    text = re.sub(
        r"\b[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\b",
        "[EMAIL]",
        text,
    )

    # 2. Ẩn danh CCCD (12 chữ số bắt đầu bằng 0)
    text = re.sub(r"\b0\d{11}\b", "[CCCD]", text)

    # 3. Ẩn danh Số điện thoại Việt Nam
    text = re.sub(
        r"(?<!\d)(?:\+84|0)(?:3|5|7|8|9|2)\d(?:[\s.-]?\d){7,8}(?!\d)",
        "[SDT]",
        text,
    )

    # 4. Ẩn danh Địa chỉ chi tiết (có ranh giới từ wb tránh bắt nhầm chữ 'ấp' trong 'cấp')
    dia_chi_chi_tiet_pattern = (
        rf"(?:{wb}(?:Số\s+\d+|\d+(?:/\d+)*)\s+(?:đường\s+|Tỉnh lộ\s+|Quốc lộ\s+|QL\s*|TL\s*)[^,\.\?\!]+(?:,\s*)?)?"
        rf"(?:{wb}(?:Ấp|Khu phố|KP|Thôn|Tổ)\s+[^,\.\?\!]+(?:,\s*)?)?"
        rf"(?:{wb}(?:Phường|Xã|Thị trấn)\s+[^,\.\?\!]+)?"
    )

    def _mask_address(match):
        matched_str = match.group(0).strip()
        if matched_str:
            trailing_comma = ", " if match.group(0).rstrip().endswith(",") else ""
            return f"[DIA_CHI]{trailing_comma}"
        return match.group(0)

    text = re.sub(dia_chi_chi_tiet_pattern, _mask_address, text, flags=re.IGNORECASE)

    # 5. Ẩn danh Họ và tên tiếng Việt
    ten_pattern = (
        rf"{wb}(?:{VIETNAMESE_SURNAMES})"
        r"(?:\s+[A-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠƯẠẢẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪỬỮỰỲỴỶỸ]"
        rf"[a-zàáâãèéêìíòóôõùúăđĩũơưạảấầẩẫậắằẳẵặẹẻẽềềểễệỉịọỏốồổỗộớờởỡợụủứừửữựỳỵỷỹ]+){{1,3}}{we}"
    )
    text = re.sub(ten_pattern, "[TEN]", text)

    # Bước cuối: Khôi phục lại nguyên vẹn các địa danh trong Whitelist
    for token, original_loc in placeholders.items():
        text = text.replace(token, original_loc)

    # Chuẩn hóa lại khoảng trắng và dấu phẩy thừa
    text = re.sub(r"\s+,", ",", text)
    text = re.sub(r"\s+", " ", text).strip()
    return text


def lowercase_preserve_tags(text: str) -> str:
    """Chuyển văn bản sang chữ thường để khớp TF-IDF nhưng giữ nguyên các thẻ [PII] in hoa."""
    text_lower = text.lower()
    for tag in ["[ten]", "[sdt]", "[cccd]", "[email]", "[dia_chi]"]:
        text_lower = text_lower.replace(tag, tag.upper())
    return text_lower


def preprocess_for_inference(raw_text: str) -> str:
    """
    Pipeline chuẩn hóa 3 bước cho API /predict:
    1. Chuẩn hóa Unicode NFC
    2. Ẩn danh hóa PII (bảo toàn địa danh Whitelist)
    3. Lowercase giữ nguyên thẻ [PII]
    """
    text_nfc = normalize_unicode_nfc(raw_text)
    if not text_nfc:
        return ""
    text_anon = anonymize_pii(text_nfc)
    text_final = lowercase_preserve_tags(text_anon)
    return text_final


if __name__ == "__main__":
    # Kiểm thử nhanh các trường hợp biên trước khi chạy Uvicorn
    test_cases = [
        "Em mới tốt nghiệp Trung cấp nghề, nhà ở 78 Quốc lộ 22, Xã Phước Vĩnh An, Củ Chi, SĐT 0909123456.",
        "Em tên Nguyễn Văn An ở Hóc Môn muốn hỏi học phí hệ Cao đẳng và Sơ cấp.",
        "Người đang chấp hành quy định hoặc tổ chức thi tại Quận 12 liên hệ an@gmail.com.",
    ]
    for i, sample in enumerate(test_cases, 1):
        print(f"Test {i} Raw  : {sample}")
        print(f"Test {i} Clean: {preprocess_for_inference(sample)}\n")
