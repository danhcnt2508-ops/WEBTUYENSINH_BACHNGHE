using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text.RegularExpressions;

namespace WEBTUYENSINH_BACHNGHE.Helpers
{
    public static class PiiMaskingHelper
    {
        //Danh sách địa danh/khu vực tuyển sinh cần bảo toàn nguyên vẹn (WhiteList)
        private static readonly HashSet<string> WhitelistedLocations = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Củ Chi",
            "Hóc Môn",
            "TP.HCM",
            "TP HCM",
            "TPHCM",
            "Tp.Hồ Chí Minh",
            "Tp Hồ Chí Minh",
            "Thành phố Hồ Chí Minh",
            "Hồ Chí Minh",
            "Quận 12",
            "Q.12",
            "Q12",
            "Tây Ninh",
            "Bình Dương",
            "Long An"
        };
        //1.Email -> [EMAIL]
        private static readonly Regex EmailRegex = new Regex(
            @"\b[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}\b", 
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        //2.Số điện thoại Việt Nam (03/05/07/08/09xxxxxxxx hoặc +84... kèm dấu cách/chấm/gạch ngang) -> [SDT]
        private static readonly Regex PhoneRegex = new Regex(
            @"(?<!\d)(?:\+84|84|0)(?:[\s.\-]?[35789])(?:[\s.\-]?\d){8}(?!\d)",
            RegexOptions.Compiled);

        //3.CCCD (12 chữ số) đứng độc lập -> [CCCD]
        private static readonly Regex CccdRegex = new Regex(
            @"(?<!\d)(?:\d{12}|\d{9})(?!\d)",
            RegexOptions.Compiled);

        // 4. Họ tên khi người dùng tự xưng -> giữ lại cụm dẫn, thay phần tên bằng [HO_TEN]
        private static readonly Regex NameRegex = new Regex(
            @"(?<prefix>\b(?:em|tôi|mình|cháu|con)\s+tên\s+(?:là\s+)?|\bhọ\s*(?:và\s*)?tên\s*[:\-]\s*)(?<name>(?!\[HO_TEN\])[^,.;:\n?!\r]+?)(?=\s*(?:,|;|\.|!|\?|\n|\r|\b(?:sđt|sdt|số\s+điện\s+thoại|điện\s+thoại|cccd|cmnd|email|mail|địa\s+chỉ|nhà\s+ở|số\s+nhà|ở|tại|sống|hiện|muốn|hỏi|cần|tư\s+vấn|học|ngành|lớp|trường|năm)\b|$))",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 5. Địa chỉ cư trú chi tiết -> giữ lại nhãn "địa chỉ:"/"nhà ở:" nếu có, thay phần chi tiết bằng [DIA_CHI]
        private static readonly Regex AddressPrefixRegex = new Regex(
            @"(?<prefix>\b(?:địa\s+chỉ(?:\s+nhà|\s+thường\s+trú|\s+tạm\s+trú)?|nhà\s+ở|cư\s+trú\s+tại|trú\s+tại)\s*[:\-]?\s*)(?<addr>[^.;\n\r?!]+?)(?=\s*(?:,|;|\.|!|\?|\n|\r|\b(?:sđt|sdt|số\s+điện\s+thoại|cccd|cmnd|email|mail|muốn|hỏi|cần|tư\s+vấn|có\s+ngành)\b|$))",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 6. Số nhà / đường / tổ / ấp / khu phố / KP đứng riêng lẻ -> [DIA_CHI]
        private static readonly Regex StreetDetailRegex = new Regex(
            @"\b(?:số\s+nhà|đường|tổ|ấp|khu\s+phố|kp\.?)\s+(?=\d|[A-ZÀ-Ỹ])[^,.;\n\r?!]+?(?=\s*(?:,|;|\.|!|\?|\n|\r|\b(?:sđt|sdt|cccd|cmnd|email|muốn|hỏi|cần|tư\s+vấn|huyện|quận|tp\.?\s*hcm|củ\s+chi|hóc\s+môn)\b|$))",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// Ẩn danh dữ liệu cá nhân (PII) trong câu hỏi tư vấn nhưng vẫn giữ nguyên các địa danh tuyển sinh (Củ Chi, Hóc Môn, ...).
        /// </summary>
        public static string MaskPii(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            string result = input;

            // Thứ tự xử lý: Email -> SĐT -> CCCD -> Họ tên -> Địa chỉ chi tiết
            result = EmailRegex.Replace(result, "[EMAIL]");
            result = PhoneRegex.Replace(result, "[SDT]");
            result = CccdRegex.Replace(result, "[CCCD]");

            result = NameRegex.Replace(result, match =>
            {
                string prefix = match.Groups["prefix"].Value;
                return prefix + "[HO_TEN]";
            });

            result = AddressPrefixRegex.Replace(result, match =>
            {
                string prefix = match.Groups["prefix"].Value;
                string addr = match.Groups["addr"].Value.Trim();

                // Nếu phần sau "địa chỉ:"/"nhà ở" chỉ là địa danh whitelist (vd: "Hóc Môn", "Củ Chi") thì giữ nguyên
                if (IsWhitelistedOnly(addr))
                {
                    return match.Value;
                }

                return prefix + "[DIA_CHI]";
            });

            result = StreetDetailRegex.Replace(result, match =>
            {
                string value = match.Value.Trim();
                if (IsWhitelistedOnly(value))
                {
                    return match.Value;
                }

                return "[DIA_CHI]";
            });

            return result;
        }

        private static bool IsWhitelistedOnly(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return true;
            }

            string cleaned = text.Trim().Trim(',', '.', ';', ':');
            return WhitelistedLocations.Contains(cleaned);
        }
    }
}