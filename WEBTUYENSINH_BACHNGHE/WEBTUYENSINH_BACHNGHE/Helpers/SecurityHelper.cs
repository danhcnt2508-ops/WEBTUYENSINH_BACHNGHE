using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Helpers
{
    public static class SecurityHelper
    {
        /// <summary>
        /// Băm chuỗi mật khẩu sang SHA-256 hex chữ thường (khớp 100% với MatKhauHash trong SQL Server)
        /// </summary>
        public static string ComputeSha256Hash(string rawData)
        {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;

            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Ghi vết thao tác vào bảng NhatKyHeThong với GiaTriCu & GiaTriMoi dạng JSON
        /// </summary>
        public static void WriteAuditLog(
            WEBTUYENSINH_BACHNGHEEntities db,
            int taiKhoanId,
            string hanhDong,
            string bangTienHanh,
            object giaTriCu,
            object giaTriMoi,
            HttpRequestBase request)
        {
            var serializer = new JavaScriptSerializer();
            string jsonCu = giaTriCu != null ? serializer.Serialize(giaTriCu) : null;
            string jsonMoi = giaTriMoi != null ? serializer.Serialize(giaTriMoi) : null;

            string ip = request?.UserHostAddress ?? "127.0.0.1";
            if (ip == "::1") ip = "127.0.0.1";

            var log = new NhatKyHeThong
            {
                TaiKhoanID = taiKhoanId,
                HanhDong = hanhDong,
                BangTienHanh = bangTienHanh,
                GiaTriCu = jsonCu,
                GiaTriMoi = jsonMoi,
                ThoiGianThucHien = DateTime.Now,
                DiaChiIP = ip
            };

            db.Set<NhatKyHeThong>().Add(log);
        }
    }
}