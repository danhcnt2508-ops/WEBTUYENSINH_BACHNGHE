using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class NganhDaoTaoController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        // GET: /NganhDaoTao/ChiTiet/5
        [AllowAnonymous]
        [HttpGet]
        public ActionResult ChiTiet(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            NganhDaoTao nganh = db.Set<NganhDaoTao>().FirstOrDefault(n => n.NganhID == id.Value);
            if (nganh == null)
            {
                return HttpNotFound();
            }

            // Lấy tối đa 4 ngành liên quan cùng trình độ đào tạo đang tuyển sinh để gợi ý
            List<NganhDaoTao> nganhLienQuan = db.Set<NganhDaoTao>()
                .Where(n => n.NganhID != nganh.NganhID
                         && n.TrinhDoDaoTao == nganh.TrinhDoDaoTao
                         && n.TrangThai == "Đang tuyển sinh")
                .OrderBy(n => n.MaNganh)
                .Take(4)
                .ToList();

            ViewBag.NganhLienQuan = nganhLienQuan;

            return View(nganh);
        }

        // GET: /NganhDaoTao/DangKyXetTuyen/5
        [AllowAnonymous]
        [HttpGet]
        public ActionResult DangKyXetTuyen(int? id)
        {
            // Kiểm tra trạng thái đăng nhập qua Session["TaiKhoanID"]
            if (Session["TaiKhoanID"] == null)
            {
                TempData["ThongBaoYeuCauDangNhap"] = "Vui lòng Đăng ký tài khoản hoặc Đăng nhập để thực hiện Nộp hồ sơ";
                return RedirectToAction("Index", "Home");
            }

            // Đã đăng nhập -> Chuyển hướng sang trang NopHoSo.cshtml (kèm nganhId để chọn sẵn ngành nếu hỗ trợ)
            if (id.HasValue)
            {
                return RedirectToAction("NopHoSo", "HoSoTuyenSinh", new { nganhId = id.Value });
            }

            return RedirectToAction("NopHoSo", "HoSoTuyenSinh");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}