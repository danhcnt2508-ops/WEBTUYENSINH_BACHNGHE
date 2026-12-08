using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using WEBTUYENSINH_BACHNGHE.Models;
namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    [AllowAnonymous]
    public class TraCuuController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        [HttpGet]
        public ActionResult Index(string tuKhoa)
        {
            ViewBag.TuKhoa = tuKhoa;

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return View();
            }

            string kw = tuKhoa.Trim();

            var ketQuaHoSo = db.Set<HoSoTuyenSinh>()
                               .Include(h => h.ThiSinh)
                               .Include(h => h.DotTuyenSinh)
                               .Include(h => h.TrangThaiHoSo)
                               .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                               .Include(h => h.NguyenVongDangKies.Select(nv => nv.ToHopXetTuyen))
                               .Include(h => h.BangCapDiemSoes)
                               .Include(h => h.LePhiTuyenSinhs)
                               .Where(h => h.MaHoSo == kw || h.ThiSinh.SoCCCD == kw)
                               .OrderByDescending(h => h.NgayNopHoSo)
                               .ToList();

            if (!ketQuaHoSo.Any())
            {
                ViewBag.ThongBao = $"Không tìm thấy hồ sơ tuyển sinh nào khớp với Mã hồ sơ hoặc Số CCCD: \"{kw}\".";
            }

            return View(ketQuaHoSo);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}