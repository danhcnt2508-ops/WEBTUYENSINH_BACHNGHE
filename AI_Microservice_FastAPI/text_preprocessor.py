# -*- coding: utf-8 -*-
"""
Module tiền xử lý văn bản tiếng Việt và ẩn danh thông tin định danh cá nhân (PII).
Đảm bảo đồng bộ 100% giữa giai đoạn huấn luyện (Notebook 02) và giai đoạn phục vụ API (FastAPI) nhằm triệt tiêu hiện tượng lệch pha dữ liệu (Training-Serving Skew).
"""

import re
import unicodedata

# Danh sách họ phổ biến tại Việt Nam phục vụ nhận diện họ tên đầy đủ
VIETNAMESE_SURNAMES = (
    r"Nguyễn|Trần|Lê|Phạm|Huỳnh|Hoàng|Phan|Vũ|Võ|Đặng|Bùi|Đỗ|Hồ|Ngô|"
    r"Dương|Lý|Trịnh|Đinh|Lâm|Đoàn|Trương|Mai|Tô|Hà|Tăng|Châu|Thạch|Quách"
)

# Danh sách 5 thẻ ẩn danh chuẩn của hệ thống
PII_TAGS = ("[TEN]", "[SDT]", "[CCCD]", "[EMAIL]", "[DIA_CHI]")


def normalize_unicode_nfc(text: str) -> str:
    """Chuẩn hóa chuỗi tiếng Việt về chuẩn dựng sẵn Unicode NFC và gom khoảng trắng thừa."""
    if not isinstance(text, str):
        return ""
    text = unicodedata.normalize("NFC", text)
    text = re.sub(r"\s+", " ", text).strip()
    return text


def anonymize_pii(text: str) -> str:
    """
    Ẩn danh hóa 5 nhóm thông tin cá nhân (PII) theo thứ tự ưu tiên từ đặc thù đến tổng quát:
    1. [EMAIL]   : Địa chỉ thư điện tử
    2. [CCCD]    : Số Căn cước công dân (12 chữ số bắt đầu bằng 0)
    3. [SDT]     : Số điện thoại di động / máy bàn Việt Nam (10-11 chữ số)
    4. [DIA_CHI] : Địa chỉ cư trú cụ thể (số nhà, ấp/khu phố, xã/phường, quận/huyện, tỉnh/TP)
    5. [TEN]     : Họ và tên đầy đủ tiếng Việt có dấu
    """
    # 1. Ẩn danh Email
    text = re.sub(
        r"\b[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\b",
        "[EMAIL]",
        text,
    )

    # 2. Ẩn danh CCCD (12 chữ số bắt đầu bằng số 0)
    text = re.sub(
        r"\b0\d{11}\b",
        "[CCCD]",
        text,
    )

    # 3. Ẩn danh Số điện thoại Việt Nam (hỗ trợ dạng viết liền hoặc ngăn cách bằng dấu chấm/gạch/cách)
    text = re.sub(
        r"(?<!\d)(?:\+84|0)(?:3|5|7|8|9|2)\d(?:[\s.-]?\d){7,8}(?!\d)",
        "[SDT]",
        text,
    )

    # 4. Ẩn danh Địa chỉ cụ thể
    dia_chi_pattern = (
        r"(?:(?:Số\s+\d+|\d+)\s+(?:đường\s+|Tỉnh lộ\s+|Quốc lộ\s+)[^,\.\?\!]+,\s*)?"
        r"(?:(?:Ấp|Khu phố|Thôn|Tổ)\s+[^,\.\?\!]+,\s*)?"
        r"(?:(?:Phường|Xã|Thị trấn)\s+[^,\.\?\!]+,\s*)?"
        r"(?:(?:Quận|Huyện|Thị xã|Thành phố)\s+[^,\.\?\!]+,\s*)?"
        r"(?:TP\.?\s*Hồ Chí Minh|TP\.?\s*HCM|Tây Ninh|Long An|Bình Dương|Đồng Nai|Củ Chi|Quận 12|Hóc Môn)"
    )
    text = re.sub(dia_chi_pattern, "[DIA_CHI]", text, flags=re.IGNORECASE)

    # 5. Ẩn danh Họ và tên tiếng Việt (Họ phổ biến + 1 đến 3 từ viết hoa tiếp theo)
    ten_pattern = (
        rf"\b(?:{VIETNAMESE_SURNAMES})"
        r"(?:\s+[A-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠƯẠẢẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪỬỮỰỲỴỶỸ]"
        r"[a-zàáâãèéêìíòóôõùúăđĩũơưạảấầẩẫậắằẳẵặẹẻẽềềểễệỉịọỏốồổỗộớờởỡợụủứừửữựỳỵỷỹ]+){1,3}\b"
    )
    text = re.sub(ten_pattern, "[TEN]", text)

    # Gom lại khoảng trắng sau khi thay thế thẻ
    text = re.sub(r"\s+", " ", text).strip()
    return text


def preprocess_for_inference(raw_text: str) -> str:
    """
    Pipeline tiền xử lý hoàn chỉnh đưa vào TfidfVectorizer lúc dự đoán:
    - Bước 1: Chuẩn hóa Unicode NFC
    - Bước 2: Ẩn danh 5 nhóm PII
    - Bước 3: Đưa văn bản về chữ thường (lowercase) nhưng khôi phục dạng IN HOA cho các thẻ [PII]
    """
    cleaned = normalize_unicode_nfc(raw_text)
    if not cleaned:
        return ""

    anonymized = anonymize_pii(cleaned)
    lowered = anonymized.lower()

    for tag in PII_TAGS:
        lowered = lowered.replace(tag.lower(), tag)

    return lowered