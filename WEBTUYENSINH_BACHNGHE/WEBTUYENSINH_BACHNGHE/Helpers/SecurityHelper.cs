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
        private const string Pbkdf2Prefix = "PBKDF2";
        private const int DefaultIterations = 100000;
        private const int SaltSizeBytes = 16;
        private const int HashSizeBytes = 32;

        /// <summary>
        /// Băm mật khẩu theo chuẩn PBKDF2-HMAC-SHA256
        /// Định dạng lưu trữ: PBKDF2$&lt;iterations&gt;$&lt;saltBase64&gt;$&lt;hashBase64&gt;
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Mật khẩu không được để trống.", nameof(password));
            }

            byte[] salt = new byte[SaltSizeBytes];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt,DefaultIterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSizeBytes);
            }

            return $"{Pbkdf2Prefix}${DefaultIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Xác thực mật khẩu hỗ trợ tương thích ngược (lazy magration):
        /// - Định dạng PBKDF2$: xác thực bằng PBKDF2-HMAC-SHA256 + so sánh thời gian hằng
        /// - Định dạng SHA-256 hex (64 ký tự cũ): xác thực bằng ComputeSha256Hash và trả về needsRehash = true.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            string trimmedStored = storedHash.Trim();

            // 1. Định dạng mới: PBKDF2$<iterations>$<saltBase64>$<hashBase64>
            if (trimmedStored.StartsWith(Pbkdf2Prefix + "$", StringComparison.Ordinal))
            {
                string[] parts = trimmedStored.Split('$');
                if (parts.Length != 4)
                {
                    return false;
                }

                if (!int.TryParse(parts[1], out int iterations) || iterations <= 0)
                {
                    return false;
                }

                byte[] salt;
                byte[] expectedHash;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expectedHash = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length == 0 || expectedHash.Length == 0)
                {
                    return false;
                }

                byte[] actualHash;
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    actualHash = pbkdf2.GetBytes(expectedHash.Length);
                }

                bool isValid = FixedTimeEquals(actualHash, expectedHash);
                if (isValid && iterations < DefaultIterations)
                {
                    needsRehash = true;
                }

                return isValid;
            }

            // 2. Định dạng cũ: SHA-256 hex 64 ký tự
            if (IsSha256Hex(trimmedStored))
            {
#pragma warning disable CS0618
                string legacyHash = ComputeSha256Hash(password);
#pragma warning restore CS0618
                byte[] actualBytes = Encoding.UTF8.GetBytes(legacyHash.ToLowerInvariant());
                byte[] expectedBytes = Encoding.UTF8.GetBytes(trimmedStored.ToLowerInvariant());

                if (FixedTimeEquals(actualBytes, expectedBytes))
                {
                    needsRehash = true;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Băm chuỗi mật khẩu sang SHA-256 hex chữ thường (giữ để tương thích ngược kiểm tra tài khoản cũ)
        /// </summary>
        [Obsolete("Chỉ dùng nội bộ trong VerifyPassword để tương thích ngược với tài khoản cũ. Vui lòng dùng HashPassword(string) cho mật khẩu mới.")]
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
        /// So sánh hai mảng byte theo thời gian hằng (constant-time) để chống timing attack.
        /// </summary>
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        private static bool IsSha256Hex(string value)
        {
            if (value == null || value.Length != 64)
            {
                return false;
            }

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool isHex = (c >= '0' && c <= '9')
                             || (c >= 'a' && c <= 'f')
                             || (c >= 'A' && c <= 'F');
                if (!isHex) return false;
            }
            return true;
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