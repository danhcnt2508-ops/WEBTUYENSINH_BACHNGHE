using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WEBTUYENSINH_BACHNGHE.Filters;
using WEBTUYENSINH_BACHNGHE.Helpers;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class TaiKhoanViewModel
    {
        public int TaiKhoanID { get; set; }
        public string TenDangNhap { get; set; }
        public string LoaiTaiKhoan { get; set; } // "CanBo" hoặc "ThiSinh"
        public int? CanBoID { get; set; }
        public int? ThiSinhID { get; set; }
        public string HoTen { get; set; }
        public string SoCCCD { get; set; }
        public int VaiTroID { get; set; }
        public string TenVaiTro { get; set; }
        public DateTime NgayTao { get; set; }
        public bool TrangThaiKhoa { get; set; }
    }

    public class QuanLyTaiKhoanController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        private bool IsCurrentUserAdmin()
        {
            return string.Equals(
                Convert.ToString(Session["TenVaiTro"]),
                "Admin",
                StringComparison.OrdinalIgnoreCase);
        }

        private int GetCurrentTaiKhoanId()
        {
            if (Session["TaiKhoanID"] == null) return 0;
            return Convert.ToInt32(Session["TaiKhoanID"]);
        }

        private ActionResult RedirectIfNotAdmin()
        {
            if (Session["TaiKhoanID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            if (!IsCurrentUserAdmin())
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return null;
        }

        private TaiKhoanViewModel BuildViewModel(TaiKhoan tk)
        {
            string hoTen = "(Chưa liên kết hồ sơ)";
            string soCCCD = null;

            if (tk.LoaiTaiKhoan == "CanBo" && tk.CanBoID.HasValue)
            {
                var cb = db.Set<CanBo>().Find(tk.CanBoID.Value);
                if (cb != null) hoTen = cb.HoTen;
            }
            else if (tk.LoaiTaiKhoan == "ThiSinh" && tk.ThiSinhID.HasValue)
            {
                var ts = db.Set<ThiSinh>().Find(tk.ThiSinhID.Value);
                if (ts != null)
                {
                    hoTen = ts.HoTen;
                    soCCCD = ts.SoCCCD;
                }
            }

            var vaiTro = db.Set<VaiTro>().Find(tk.VaiTroID);

            return new TaiKhoanViewModel
            {
                TaiKhoanID = tk.TaiKhoanID,
                TenDangNhap = tk.TenDangNhap,
                LoaiTaiKhoan = tk.LoaiTaiKhoan,
                CanBoID = tk.CanBoID,
                ThiSinhID = tk.ThiSinhID,
                HoTen = hoTen,
                SoCCCD = soCCCD,
                VaiTroID = tk.VaiTroID,
                TenVaiTro = vaiTro != null ? vaiTro.TenVaiTro : "",
                NgayTao = tk.NgayTao,
                TrangThaiKhoa = tk.TrangThaiKhoa
            };
        }

        // =========================================================================
        // DANH SÁCH TÀI KHOẢN (LỌC THEO LOẠI & TÌM KIẾM)
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.View)]
        public ActionResult Index(string loaiTaiKhoan, string keyword)
        {
            var deny = RedirectIfNotAdmin();
            if (deny != null) return deny;

            string filterLoai = (loaiTaiKhoan ?? "").Trim();
            string cleanKeyword = (keyword ?? "").Trim();

            var query = db.Set<TaiKhoan>().AsQueryable();

            if (filterLoai == "CanBo" || filterLoai == "ThiSinh")
            {
                query = query.Where(t => t.LoaiTaiKhoan == filterLoai);
            }

            var listEntities = query.OrderByDescending(t => t.NgayTao).ToList();

            // Nạp map liên kết để tránh N+1 query
            var vaiTroMap = db.Set<VaiTro>().ToDictionary(v => v.VaiTroID, v => v.TenVaiTro);
            var canBoMap = db.Set<CanBo>().ToDictionary(c => c.CanBoID, c => c.HoTen);
            var thiSinhMap = db.Set<ThiSinh>().ToDictionary(s => s.ThiSinhID, s => new { s.HoTen, s.SoCCCD });

            var result = listEntities.Select(tk =>
            {
                string hoTen = "(Chưa liên kết)";
                string soCCCD = null;

                if (tk.LoaiTaiKhoan == "CanBo" && tk.CanBoID.HasValue && canBoMap.ContainsKey(tk.CanBoID.Value))
                {
                    hoTen = canBoMap[tk.CanBoID.Value];
                }
                else if (tk.LoaiTaiKhoan == "ThiSinh" && tk.ThiSinhID.HasValue && thiSinhMap.ContainsKey(tk.ThiSinhID.Value))
                {
                    hoTen = thiSinhMap[tk.ThiSinhID.Value].HoTen;
                    soCCCD = thiSinhMap[tk.ThiSinhID.Value].SoCCCD;
                }

                return new TaiKhoanViewModel
                {
                    TaiKhoanID = tk.TaiKhoanID,
                    TenDangNhap = tk.TenDangNhap,
                    LoaiTaiKhoan = tk.LoaiTaiKhoan,
                    CanBoID = tk.CanBoID,
                    ThiSinhID = tk.ThiSinhID,
                    HoTen = hoTen,
                    SoCCCD = soCCCD,
                    VaiTroID = tk.VaiTroID,
                    TenVaiTro = vaiTroMap.ContainsKey(tk.VaiTroID) ? vaiTroMap[tk.VaiTroID] : "",
                    NgayTao = tk.NgayTao,
                    TrangThaiKhoa = tk.TrangThaiKhoa
                };
            }).ToList();

            if (!string.IsNullOrEmpty(cleanKeyword))
            {
                string kwLower = cleanKeyword.ToLowerInvariant();
                result = result.Where(x =>
                    (!string.IsNullOrEmpty(x.TenDangNhap) && x.TenDangNhap.ToLowerInvariant().Contains(kwLower)) ||
                    (!string.IsNullOrEmpty(x.HoTen) && x.HoTen.ToLowerInvariant().Contains(kwLower))
                ).ToList();
            }

            // Đếm tổng phục vụ badge trên tab
            ViewBag.TongTatCa = db.Set<TaiKhoan>().Count();
            ViewBag.TongCanBo = db.Set<TaiKhoan>().Count(t => t.LoaiTaiKhoan == "CanBo");
            ViewBag.TongThiSinh = db.Set<TaiKhoan>().Count(t => t.LoaiTaiKhoan == "ThiSinh");
            ViewBag.LoaiTaiKhoan = filterLoai;
            ViewBag.Keyword = cleanKeyword;
            ViewBag.CurrentTaiKhoanID = GetCurrentTaiKhoanId();

            return View(result);
        }

        // =========================================================================
        // XEM CHI TIẾT TÀI KHOẢN (KHÔNG HIỂN THỊ MatKhauHash)
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.View)]
        public ActionResult Details(int id)
        {
            var deny = RedirectIfNotAdmin();
            if (deny != null) return deny;

            var tk = db.Set<TaiKhoan>().Find(id);
            if (tk == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản yêu cầu.";
                return RedirectToAction("Index");
            }

            var vm = BuildViewModel(tk);
            ViewBag.CurrentTaiKhoanID = GetCurrentTaiKhoanId();
            return View(vm);
        }

        // =========================================================================
        // CẬP NHẬT VAI TRÒ / KHÓA-MỞ KHÓA / ĐẶT LẠI MẬT KHẨU
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.Update)]
        public ActionResult Edit(int id)
        {
            var deny = RedirectIfNotAdmin();
            if (deny != null) return deny;

            var tk = db.Set<TaiKhoan>().Find(id);
            if (tk == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản yêu cầu.";
                return RedirectToAction("Index");
            }

            var vm = BuildViewModel(tk);
            ViewBag.DanhSachVaiTro = new SelectList(db.Set<VaiTro>().OrderBy(v => v.TenVaiTro).ToList(), "VaiTroID", "TenVaiTro", tk.VaiTroID);
            ViewBag.IsSelf = (tk.TaiKhoanID == GetCurrentTaiKhoanId());
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.Update)]
        public ActionResult Edit(int id, int VaiTroID, bool TrangThaiKhoa, string MatKhauMoi, string XacNhanMatKhauMoi)
        {
            var deny = RedirectIfNotAdmin();
            if (deny != null) return deny;

            var tk = db.Set<TaiKhoan>().Find(id);
            if (tk == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản cần cập nhật.";
                return RedirectToAction("Index");
            }

            int currentTaiKhoanId = GetCurrentTaiKhoanId();
            bool isSelf = (tk.TaiKhoanID == currentTaiKhoanId);

            // Helper trả lại View khi có lỗi
            Func<string, ActionResult> returnWithError = (msg) =>
            {
                ViewBag.Error = msg;
                var vmErr = BuildViewModel(tk);
                ViewBag.DanhSachVaiTro = new SelectList(db.Set<VaiTro>().OrderBy(v => v.TenVaiTro).ToList(), "VaiTroID", "TenVaiTro", VaiTroID);
                ViewBag.IsSelf = isSelf;
                return View(vmErr);
            };

            var vaiTroMoi = db.Set<VaiTro>().Find(VaiTroID);
            if (vaiTroMoi == null)
            {
                return returnWithError("Vai trò được chọn không tồn tại trong hệ thống.");
            }

            // Ngăn chặn Admin tự khóa hoặc tự hạ quyền chính mình
            if (isSelf)
            {
                if (TrangThaiKhoa)
                {
                    return returnWithError("Bạn không thể tự khóa chính tài khoản Admin đang đăng nhập.");
                }
                if (!string.Equals(vaiTroMoi.TenVaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return returnWithError("Bạn không thể tự hạ quyền của chính tài khoản Admin đang đăng nhập.");
                }
            }

            // Kiểm tra mật khẩu mới (chỉ xử lý nếu người dùng có nhập)
            bool daDatLaiMatKhau = false;
            string cleanNewPass = (MatKhauMoi ?? "").Trim();
            string cleanConfirmPass = (XacNhanMatKhauMoi ?? "").Trim();

            if (!string.IsNullOrEmpty(cleanNewPass) || !string.IsNullOrEmpty(cleanConfirmPass))
            {
                if (cleanNewPass.Length < 6)
                {
                    return returnWithError("Mật khẩu mới phải có ít nhất 6 ký tự.");
                }
                if (cleanNewPass != cleanConfirmPass)
                {
                    return returnWithError("Mật khẩu mới và xác nhận mật khẩu không khớp.");
                }
                daDatLaiMatKhau = true;
            }

            // Chụp giá trị cũ (KHÔNG ghi mật khẩu thô hoặc hash vào log)
            var giaTriCu = new
            {
                tk.TaiKhoanID,
                tk.TenDangNhap,
                tk.LoaiTaiKhoan,
                tk.VaiTroID,
                tk.TrangThaiKhoa
            };

            // Cập nhật chỉ các trường được phép
            tk.VaiTroID = VaiTroID;
            tk.TrangThaiKhoa = TrangThaiKhoa;
            if (daDatLaiMatKhau)
            {
                tk.MatKhauHash = SecurityHelper.ComputeSha256Hash(cleanNewPass);
            }

            var giaTriMoi = new
            {
                tk.TaiKhoanID,
                tk.TenDangNhap,
                tk.LoaiTaiKhoan,
                tk.VaiTroID,
                tk.TrangThaiKhoa,
                DaDatLaiMatKhau = daDatLaiMatKhau
            };

            SecurityHelper.WriteAuditLog(
                db,
                currentTaiKhoanId,
                "UPDATE_TAIKHOAN",
                "TaiKhoan",
                giaTriCu,
                giaTriMoi,
                Request
            );

            db.SaveChanges();

            TempData["Success"] = $"Đã cập nhật thành công tài khoản '{tk.TenDangNhap}'" +
                                  (daDatLaiMatKhau ? " (đã đặt lại mật khẩu)." : ".");
            return RedirectToAction("Index", new { loaiTaiKhoan = tk.LoaiTaiKhoan });
        }

        // =========================================================================
        // XÓA TÀI KHOẢN (AN TOÀN VỚI KHÓA NGOẠI & CHẶN TỰ XÓA)
        // =========================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.Delete)]
        public ActionResult Delete(int id)
        {
            var deny = RedirectIfNotAdmin();
            if (deny != null) return deny;

            int currentTaiKhoanId = GetCurrentTaiKhoanId();

            var tk = db.Set<TaiKhoan>().Find(id);
            if (tk == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản cần xóa.";
                return RedirectToAction("Index");
            }

            if (tk.TaiKhoanID == currentTaiKhoanId)
            {
                TempData["Error"] = "Bạn không thể tự xóa chính tài khoản Admin đang đăng nhập.";
                return RedirectToAction("Index");
            }

            var giaTriCu = new
            {
                tk.TaiKhoanID,
                tk.TenDangNhap,
                tk.LoaiTaiKhoan,
                tk.VaiTroID,
                tk.TrangThaiKhoa
            };

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Set<TaiKhoan>().Remove(tk);

                    SecurityHelper.WriteAuditLog(
                        db,
                        currentTaiKhoanId,
                        "DELETE_TAIKHOAN",
                        "TaiKhoan",
                        giaTriCu,
                        null,
                        Request
                    );

                    db.SaveChanges();
                    transaction.Commit();

                    TempData["Success"] = $"Đã xóa tài khoản '{giaTriCu.TenDangNhap}' khỏi hệ thống.";
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    TempData["Error"] = $"Không thể xóa tài khoản '{giaTriCu.TenDangNhap}' do đang có dữ liệu lịch sử/nhật ký liên kết (ràng buộc khóa ngoại). Vui lòng sử dụng chức năng 'Khóa tài khoản' thay thế.";
                }
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}