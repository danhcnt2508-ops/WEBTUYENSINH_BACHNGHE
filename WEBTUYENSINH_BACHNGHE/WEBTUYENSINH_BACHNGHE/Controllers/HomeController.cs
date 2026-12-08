using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WEBTUYENSINH_BACHNGHE.Models; // Khai báo namespace chứa Entity Framework/DbContext


namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class HomeController : Controller
    {
        // Khởi tạo DbContext từ file MyDbModel.edmx
        private WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();
        public ActionResult Index()
        {
            // Lấy danh sách ngành đào tạo từ CSDL MySQL/SSMS
            var dsNganh = db.NganhDaoTaos.ToList();

            // Ví dụ trong Controller của bạn:
            ViewBag.ListNganh = db.NganhDaoTaos.ToList();

            // Truyền dsNganh vào View để Model không bị null
            return View(dsNganh);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}