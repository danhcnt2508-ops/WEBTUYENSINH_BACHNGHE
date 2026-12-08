using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using WEBTUYENSINH_BACHNGHE.Filters;
using WEBTUYENSINH_BACHNGHE.Helpers;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class AccountController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        // =========================================================================
        // ĐĂNG NHẬP TÀI KHOẢN
        // =========================================================================
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string tenDangNhap, string matKhau, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Tên đăng nhập (Mã cán bộ hoặc Số CCCD) và Mật khẩu.";
                return View();
            }

            string cleanUser = tenDangNhap.Trim();
            string hashedPassword = SecurityHelper.ComputeSha256Hash(matKhau.Trim());

            var taiKhoan = db.Set<TaiKhoan>()
                             .FirstOrDefault(t => t.TenDangNhap == cleanUser && t.MatKhauHash == hashedPassword);

            if (taiKhoan == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                return View();
            }

            if (taiKhoan.TrangThaiKhoa)
            {
                ViewBag.Error = "Tài khoản của bạn đang bị tạm khóa. Vui lòng liên hệ Phòng Đào tạo.";
                return View();
            }

            // Lấy thông tin Vai trò và Họ tên hiển thị (Cán bộ hoặc Thí sinh)
            var vaiTro = db.Set<VaiTro>().Find(taiKhoan.VaiTroID);
            string hoTenHienThi = cleanUser;

            if (taiKhoan.LoaiTaiKhoan == "CanBo" && taiKhoan.CanBoID.HasValue)
            {
                var cb = db.Set<CanBo>().Find(taiKhoan.CanBoID.Value);
                if (cb != null) hoTenHienThi = cb.HoTen;
            }
            else if (taiKhoan.LoaiTaiKhoan == "ThiSinh" && taiKhoan.ThiSinhID.HasValue)
            {
                var ts = db.Set<ThiSinh>().Find(taiKhoan.ThiSinhID.Value);
                if (ts != null) hoTenHienThi = ts.HoTen;
            }

            // Lưu thông tin định danh & phân quyền vào Session
            Session["TaiKhoanID"] = taiKhoan.TaiKhoanID;
            Session["TenDangNhap"] = taiKhoan.TenDangNhap;
            Session["HoTen"] = hoTenHienThi;
            Session["LoaiTaiKhoan"] = taiKhoan.LoaiTaiKhoan;
            Session["VaiTroID"] = taiKhoan.VaiTroID;
            Session["TenVaiTro"] = vaiTro != null ? vaiTro.TenVaiTro : "";
            Session["CanBoID"] = taiKhoan.CanBoID;
            Session["ThiSinhID"] = taiKhoan.ThiSinhID;

            // Điều hướng sau đăng nhập
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (taiKhoan.LoaiTaiKhoan == "ThiSinh")
            {
                return RedirectToAction("HoSoCuaToi", "HoSoTuyenSinh");
            }
            else
            {
                return RedirectToAction("DanhSachDuyet", "HoSoTuyenSinh");
            }
        }

        // =========================================================================
        // ĐĂNG XUẤT TÀI KHOẢN
        // =========================================================================

        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }

        // =========================================================================
        // TỪ CHỐI TRUY CẬP (ACCESS DENIED)
        // =========================================================================

        [HttpGet]
        public ActionResult AccessDenied()
        {
            return View();
        }

        // =========================================================================
        // FR-01.1: THÍ SINH TỰ ĐĂNG KÝ TÀI KHOẢN MỚI (TẠO ThiSinh + TaiKhoan)
        // =========================================================================

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(
            string HoTen,
            DateTime NgaySinh,
            string GioiTinh,
            string SoCCCD,
            string DanToc,
            string SoDienThoai,
            string DiaChiThuongTruXa,
            string DiaChiThuongTruTinh,
            string DiaChiTamTruXa,
            string DiaChiTamTruTinh,
            string MatKhau,
            string XacNhanMatKhau)
        {
            string cleanCCCD = (SoCCCD ?? "").Trim();
            string cleanSDT = (SoDienThoai ?? "").Trim();
            string cleanHoTen = (HoTen ?? "").Trim();

            // 1. Kiểm tra dữ liệu đầu vào cơ bản
            if (string.IsNullOrWhiteSpace(cleanHoTen) || string.IsNullOrWhiteSpace(cleanCCCD) || string.IsNullOrWhiteSpace(MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Họ tên, Số CCCD và Mật khẩu.";
                return View();
            }

            if (cleanCCCD.Length != 12 || !cleanCCCD.All(char.IsDigit))
            {
                ViewBag.Error = "Số CCCD phải gồm đúng 12 chữ số.";
                return View();
            }

            if (MatKhau.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }

            if (MatKhau != XacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            // 2. Kiểm tra trùng lặp Số CCCD hoặc Số điện thoại
            bool trungCCCD = db.Set<ThiSinh>().Any(t => t.SoCCCD == cleanCCCD)
                             || db.Set<TaiKhoan>().Any(tk => tk.TenDangNhap == cleanCCCD);
            if (trungCCCD)
            {
                ViewBag.Error = $"Số CCCD {cleanCCCD} đã được đăng ký trên hệ thống. Vui lòng đăng nhập hoặc dùng chức năng tra cứu.";
                return View();
            }

            if (!string.IsNullOrWhiteSpace(cleanSDT) && db.Set<ThiSinh>().Any(t => t.SoDienThoai == cleanSDT))
            {
                ViewBag.Error = $"Số điện thoại {cleanSDT} đã gắn với một hồ sơ thí sinh khác.";
                return View();
            }

            // 3. Khởi tạo giao dịch đồng thời trên ThiSinh, TaiKhoan và NhatKyHeThong
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var roleThiSinh = db.Set<VaiTro>().FirstOrDefault(v => v.TenVaiTro == "ThiSinh");
                    if (roleThiSinh == null)
                    {
                        ViewBag.Error = "Lỗi cấu hình hệ thống: Chưa khởi tạo vai trò 'ThiSinh' trong CSDL.";
                        return View();
                    }

                    var thiSinhMoi = new ThiSinh
                    {
                        HoTen = cleanHoTen,
                        NgaySinh = NgaySinh,
                        GioiTinh = string.IsNullOrWhiteSpace(GioiTinh) ? "Nam" : GioiTinh,
                        SoCCCD = cleanCCCD,
                        DanToc = string.IsNullOrWhiteSpace(DanToc) ? "Kinh" : DanToc.Trim(),
                        SoDienThoai = cleanSDT,
                        DiaChiThuongTruXa = (DiaChiThuongTruXa ?? "").Trim(),
                        DiaChiThuongTruTinh = (DiaChiThuongTruTinh ?? "").Trim(),
                        DiaChiTamTruXa = string.IsNullOrWhiteSpace(DiaChiTamTruXa) ? null : DiaChiTamTruXa.Trim(),
                        DiaChiTamTruTinh = string.IsNullOrWhiteSpace(DiaChiTamTruTinh) ? null : DiaChiTamTruTinh.Trim(),
                        AnhThe = null
                    };

                    db.Set<ThiSinh>().Add(thiSinhMoi);
                    db.SaveChanges(); // Sinh ThiSinhID

                    var taiKhoanMoi = new TaiKhoan
                    {
                        TenDangNhap = cleanCCCD, // Quy ước chuẩn: TenDangNhap của thí sinh chính là SoCCCD
                        MatKhauHash = SecurityHelper.ComputeSha256Hash(MatKhau.Trim()),
                        LoaiTaiKhoan = "ThiSinh",
                        CanBoID = null,
                        ThiSinhID = thiSinhMoi.ThiSinhID,
                        VaiTroID = roleThiSinh.VaiTroID,
                        NgayTao = DateTime.Now,
                        TrangThaiKhoa = false
                    };

                    db.Set<TaiKhoan>().Add(taiKhoanMoi);
                    db.SaveChanges(); // Sinh TaiKhoanID

                    // Ghi Audit Log khởi tạo tài khoản thí sinh
                    SecurityHelper.WriteAuditLog(
                        db,
                        taiKhoanMoi.TaiKhoanID,
                        "REGISTER_THISINH",
                        "ThiSinh",
                        null,
                        new
                        {
                            ThiSinhID = thiSinhMoi.ThiSinhID,
                            HoTen = thiSinhMoi.HoTen,
                            SoCCCD = thiSinhMoi.SoCCCD,
                            SoDienThoai = thiSinhMoi.SoDienThoai
                        },
                        Request
                    );

                    db.SaveChanges();
                    transaction.Commit();

                    TempData["Success"] = $"Đăng ký thành công! Tên đăng nhập của bạn là Số CCCD: {cleanCCCD}. Hãy đăng nhập để nộp hồ sơ.";
                    return RedirectToAction("Login", "Account");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ViewBag.Error = "Không thể hoàn tất đăng ký: " + ex.Message;
                    return View();
                }
            }
        }

        // =========================================================================
        // FR-01.1 & NFR-01: CẬP NHẬT THÔNG TIN CÁ NHÂN (PII) & GHI AUDIT LOG
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.Update)]
        public ActionResult ThongTinCaNhan()
        {
            if (Session["ThiSinhID"] == null)
            {
                TempData["Error"] = "Chức năng cập nhật hồ sơ cá nhân chỉ áp dụng cho tài khoản Thí sinh.";
                return RedirectToAction("DanhSachDuyet", "HoSoTuyenSinh");
            }

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);
            var thiSinh = db.Set<ThiSinh>().Find(thiSinhId);
            if (thiSinh == null) return HttpNotFound();

            return View(thiSinh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QL_TaiKhoan_PII", PermissionAction.Update)]
        public ActionResult ThongTinCaNhan(
            string HoTen,
            DateTime NgaySinh,
            string GioiTinh,
            string DanToc,
            string SoDienThoai,
            string DiaChiThuongTruXa,
            string DiaChiThuongTruTinh,
            string DiaChiTamTruXa,
            string DiaChiTamTruTinh)
        {
            if (Session["ThiSinhID"] == null) return RedirectToAction("Login");

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);
            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);

            var thiSinh = db.Set<ThiSinh>().Find(thiSinhId);
            if (thiSinh == null) return HttpNotFound();

            string cleanSDT = (SoDienThoai ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(cleanSDT)
                && db.Set<ThiSinh>().Any(t => t.SoDienThoai == cleanSDT && t.ThiSinhID != thiSinhId))
            {
                ViewBag.Error = $"Số điện thoại {cleanSDT} đã được sử dụng bởi thí sinh khác.";
                return View(thiSinh);
            }

            // 1. Chụp dữ liệu PII cũ trước khi sửa để ghi Audit Log
            var giaTriCu = new
            {
                thiSinh.HoTen,
                NgaySinh = thiSinh.NgaySinh.ToString("yyyy-MM-dd"),
                thiSinh.GioiTinh,
                thiSinh.DanToc,
                thiSinh.SoDienThoai,
                thiSinh.DiaChiThuongTruXa,
                thiSinh.DiaChiThuongTruTinh,
                thiSinh.DiaChiTamTruXa,
                thiSinh.DiaChiTamTruTinh
            };

            // 2. Cập nhật dữ liệu mới (Không cho đổi SoCCCD vì là khóa định danh TenDangNhap)
            thiSinh.HoTen = (HoTen ?? thiSinh.HoTen).Trim();
            thiSinh.NgaySinh = NgaySinh;
            thiSinh.GioiTinh = GioiTinh;
            thiSinh.DanToc = (DanToc ?? "").Trim();
            thiSinh.SoDienThoai = cleanSDT;
            thiSinh.DiaChiThuongTruXa = (DiaChiThuongTruXa ?? "").Trim();
            thiSinh.DiaChiThuongTruTinh = (DiaChiThuongTruTinh ?? "").Trim();
            thiSinh.DiaChiTamTruXa = string.IsNullOrWhiteSpace(DiaChiTamTruXa) ? null : DiaChiTamTruXa.Trim();
            thiSinh.DiaChiTamTruTinh = string.IsNullOrWhiteSpace(DiaChiTamTruTinh) ? null : DiaChiTamTruTinh.Trim();

            var giaTriMoi = new
            {
                thiSinh.HoTen,
                NgaySinh = thiSinh.NgaySinh.ToString("yyyy-MM-dd"),
                thiSinh.GioiTinh,
                thiSinh.DanToc,
                thiSinh.SoDienThoai,
                thiSinh.DiaChiThuongTruXa,
                thiSinh.DiaChiThuongTruTinh,
                thiSinh.DiaChiTamTruXa,
                thiSinh.DiaChiTamTruTinh
            };

            // 3. Ghi vết vào NhatKyHeThong
            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                "UPDATE_PII_THISINH",
                "ThiSinh",
                giaTriCu,
                giaTriMoi,
                Request
            );

            db.SaveChanges();

            // Đồng bộ lại Họ tên hiển thị trên thanh Menu
            Session["HoTen"] = thiSinh.HoTen;
            TempData["Success"] = "Đã cập nhật thông tin cá nhân thành công và lưu vết bảo mật hệ thống.";

            return RedirectToAction("ThongTinCaNhan");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}