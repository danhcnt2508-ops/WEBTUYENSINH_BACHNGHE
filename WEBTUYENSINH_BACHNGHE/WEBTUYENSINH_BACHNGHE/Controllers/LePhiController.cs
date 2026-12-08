using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WEBTUYENSINH_BACHNGHE.Filters;
using WEBTUYENSINH_BACHNGHE.Helpers;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class LePhiController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        // =========================================================================
        // FR-05.1: THÍ SINH XEM THÔNG TIN CHUYỂN KHOẢN MÔ PHỎNG & BÁO ĐÃ CHUYỂN
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("QuanLy_LePhi", PermissionAction.View)]
        public ActionResult ThanhToanMoPhong(int hoSoId)
        {
            var hoSo = db.Set<HoSoTuyenSinh>()
                         .Include(h => h.ThiSinh)
                         .Include(h => h.DotTuyenSinh)
                         .Include(h => h.TrangThaiHoSo)
                         .Include(h => h.LePhiTuyenSinhs)
                         .FirstOrDefault(h => h.HoSoID == hoSoId);

            if (hoSo == null) return HttpNotFound();

            // Nếu đăng nhập bằng tài khoản Thí sinh -> chỉ được xem lệ phí hồ sơ của chính mình
            if (Session["LoaiTaiKhoan"]?.ToString() == "ThiSinh" && Session["ThiSinhID"] != null)
            {
                int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);
                if (hoSo.ThiSinhID != thiSinhId)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
            }

            // Đảm bảo luôn có bản ghi LePhiTuyenSinh (30.000 VNĐ)
            var lePhi = hoSo.LePhiTuyenSinhs.FirstOrDefault();
            if (lePhi == null)
            {
                lePhi = new LePhiTuyenSinh
                {
                    HoSoID = hoSo.HoSoID,
                    SoTien = 30000,
                    PhuongThucThanhToan = "Chuyển khoản",
                    MaGiaoDich = "GD" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    TrangThaiThanhToan = "Chờ xác nhận",
                    NgayThanhToan = null
                };
                db.Set<LePhiTuyenSinh>().Add(lePhi);
                db.SaveChanges();
            }

            ViewBag.HoSo = hoSo;
            return View(lePhi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QuanLy_LePhi", PermissionAction.Create)]
        public ActionResult XacNhanChuyenKhoan(int hoSoId, string phuongThuc)
        {
            var hoSo = db.Set<HoSoTuyenSinh>()
                         .Include(h => h.LePhiTuyenSinhs)
                         .FirstOrDefault(h => h.HoSoID == hoSoId);

            if (hoSo == null) return HttpNotFound();

            var lePhi = hoSo.LePhiTuyenSinhs.FirstOrDefault();
            if (lePhi == null) return HttpNotFound();

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);

            if (lePhi.TrangThaiThanhToan == "Đã thanh toán")
            {
                TempData["Success"] = "Giao dịch lệ phí này đã được cán bộ xác nhận thanh toán trước đó.";
                return RedirectToAction("ThanhToanMoPhong", new { hoSoId = hoSoId });
            }

            var giaTriCu = new
            {
                MaHoSo = hoSo.MaHoSo,
                lePhi.MaGiaoDich,
                lePhi.PhuongThucThanhToan,
                lePhi.TrangThaiThanhToan,
                hoSo.GhiChu
            };

            lePhi.PhuongThucThanhToan = string.IsNullOrWhiteSpace(phuongThuc) ? "Chuyển khoản" : phuongThuc;
            lePhi.TrangThaiThanhToan = "Chờ xác nhận";
            hoSo.GhiChu = $"Thí sinh đã báo chuyển khoản lệ phí ({lePhi.MaGiaoDich}) lúc {DateTime.Now:dd/MM/yyyy HH:mm} - Chờ cán bộ đối soát.";

            var giaTriMoi = new
            {
                MaHoSo = hoSo.MaHoSo,
                lePhi.MaGiaoDich,
                lePhi.PhuongThucThanhToan,
                lePhi.TrangThaiThanhToan,
                hoSo.GhiChu
            };

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                "BAO_CHUYENKHOAN_LEPHI",
                "LePhiTuyenSinh",
                giaTriCu,
                giaTriMoi,
                Request
            );

            db.SaveChanges();

            TempData["Success"] = $"Hệ thống đã ghi nhận thông báo chuyển khoản (Mã GD: {lePhi.MaGiaoDich}). Cán bộ tuyển sinh sẽ đối soát và xác nhận trong thời gian sớm nhất.";
            return RedirectToAction("ThanhToanMoPhong", new { hoSoId = hoSoId });
        }

        // =========================================================================
        // FR-05.2: CÁN BỘ DUYỆT XÉT TUYỂN QUẢN LÝ & XÁC NHẬN THU LỆ PHÍ
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("QuanLy_LePhi", PermissionAction.View)]
        public ActionResult QuanLyLePhi(string trangThai, string keyword)
        {
            var query = db.Set<LePhiTuyenSinh>()
                          .Include(lp => lp.HoSoTuyenSinh)
                          .Include(lp => lp.HoSoTuyenSinh.ThiSinh)
                          .Include(lp => lp.HoSoTuyenSinh.DotTuyenSinh)
                          .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(lp => lp.TrangThaiThanhToan == trangThai);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(lp =>
                    lp.MaGiaoDich.Contains(kw) ||
                    lp.HoSoTuyenSinh.MaHoSo.Contains(kw) ||
                    lp.HoSoTuyenSinh.ThiSinh.HoTen.Contains(kw) ||
                    lp.HoSoTuyenSinh.ThiSinh.SoCCCD.Contains(kw));
            }

            var danhSach = query.OrderByDescending(lp => lp.LePhiID).ToList();

            ViewBag.TrangThai = trangThai;
            ViewBag.Keyword = keyword;
            ViewBag.TongDaThu = db.Set<LePhiTuyenSinh>()
                                  .Where(x => x.TrangThaiThanhToan == "Đã thanh toán")
                                  .Select(x => (decimal?)x.SoTien).Sum() ?? 0m;
            ViewBag.SoChoXacNhan = db.Set<LePhiTuyenSinh>()
                                     .Count(x => x.TrangThaiThanhToan == "Chờ xác nhận");

            return View(danhSach);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QuanLy_LePhi", PermissionAction.Update)]
        public ActionResult XacNhanThuPhi(int lePhiId, string trangThaiMoi)
        {
            var lePhi = db.Set<LePhiTuyenSinh>()
                          .Include(lp => lp.HoSoTuyenSinh)
                          .FirstOrDefault(lp => lp.LePhiID == lePhiId);

            if (lePhi == null) return HttpNotFound();

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);

            var giaTriCu = new
            {
                MaHoSo = lePhi.HoSoTuyenSinh?.MaHoSo,
                lePhi.MaGiaoDich,
                lePhi.TrangThaiThanhToan,
                NgayThanhToan = lePhi.NgayThanhToan?.ToString("yyyy-MM-dd HH:mm:ss")
            };

            lePhi.TrangThaiThanhToan = trangThaiMoi;
            if (trangThaiMoi == "Đã thanh toán")
            {
                lePhi.NgayThanhToan = DateTime.Now;
            }
            else if (trangThaiMoi == "Hủy")
            {
                lePhi.NgayThanhToan = null;
            }

            var giaTriMoi = new
            {
                MaHoSo = lePhi.HoSoTuyenSinh?.MaHoSo,
                lePhi.MaGiaoDich,
                lePhi.TrangThaiThanhToan,
                NgayThanhToan = lePhi.NgayThanhToan?.ToString("yyyy-MM-dd HH:mm:ss"),
                SoTien = lePhi.SoTien
            };

            string hanhDong = trangThaiMoi == "Đã thanh toán" ? "XACNHAN_LEPHI" : "HUY_LEPHI";

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                hanhDong,
                "LePhiTuyenSinh",
                giaTriCu,
                giaTriMoi,
                Request
            );

            db.SaveChanges();

            TempData["Success"] = $"Đã cập nhật giao dịch {lePhi.MaGiaoDich} (Hồ sơ {lePhi.HoSoTuyenSinh?.MaHoSo}) sang trạng thái [{trangThaiMoi}] và ghi vết Audit Log.";
            return RedirectToAction("QuanLyLePhi");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}