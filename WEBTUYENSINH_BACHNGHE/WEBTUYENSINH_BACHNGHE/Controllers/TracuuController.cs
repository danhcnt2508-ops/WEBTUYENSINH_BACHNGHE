using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Text.RegularExpressions;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class TraCuuController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        private const string ThongBaoKhongKhop =
            "Không tìm thấy thông tin hồ sơ khớp đồng thời với Mã hồ sơ và Số CCCD đã nhập.";

        //GET: /TraCuu/Index
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.MaHoSo = string.Empty;
            ViewBag.SoCCCD = string.Empty;
            return View((TraCuuKetQuaViewModel)null);
        }

        //POST: /TraCuu/Index
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string maHoSo, string soCCCD)
        {
            string maHoSoClean = (maHoSo ?? string.Empty).Trim();
            string soCCCDClean = (soCCCD ?? string.Empty).Trim();

            ViewBag.MaHoSo = maHoSoClean;
            ViewBag.SoCCCD = soCCCDClean;

            //1. Kiểm tra bắt buộc nhập đồng thời cả 2 thông tin khóa kép
            if (string.IsNullOrWhiteSpace(maHoSoClean) || string.IsNullOrWhiteSpace(soCCCDClean))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ cả Mã hồ sơ và Số CCCD để tra cứu thông tin hồ sơ.";
                return View((TraCuuKetQuaViewModel)null);
            }

            //2. Kiểm tra định dạng Số CCCD (12 chữ số)
            if (!Regex.IsMatch(soCCCDClean, @"^\d{12}$"))
            {
                ViewBag.ErrorMessage = "Số CCCD không hợp lệ. Vui lòng nhập 12 chữ số.";
                return View((TraCuuKetQuaViewModel)null);
            }

            //3.Truy vấn đối chiếu đồng thời MaHoSo (không phân việt hoa/thường) và SoCCCD
            string maHoSoUpper = maHoSoClean.ToUpper();

            var hoSo = db.Set<HoSoTuyenSinh>()
                               .Include(h => h.ThiSinh)
                               .Include(h => h.DotTuyenSinh)
                               .Include(h => h.TrangThaiHoSo)
                               .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                               .Include(h => h.NguyenVongDangKies.Select(nv => nv.ToHopXetTuyen))
                               .Include(h => h.BangCapDiemSoes)
                               .Include(h => h.LePhiTuyenSinhs)
                               .AsNoTracking()
                               .FirstOrDefault(h => h.MaHoSo == maHoSoUpper
                                                && h.ThiSinh.SoCCCD == soCCCDClean);
            
            //4. Từ chối hiển thị và trả thông báo chung duy nhất (chống Enumeration Attack)
            if (hoSo == null)
            {
                ViewBag.ErrorMessage = ThongBaoKhongKhop;
                return View((TraCuuKetQuaViewModel)null);
            }

            //5. Đóng gói dữ liệu sang ViewModel và che một phần PII nhạy cảm
            var bangCap = hoSo.BangCapDiemSoes.FirstOrDefault();
            var lePhi = hoSo.LePhiTuyenSinhs.FirstOrDefault();

            var viewModel = new TraCuuKetQuaViewModel
            {
                MaHoSo = hoSo.MaHoSo,
                TenDot = hoSo.DotTuyenSinh != null ? hoSo.DotTuyenSinh.TenDot : "Chưa xác định",
                NgayNopHoSo = hoSo.NgayNopHoSo,
                TenTrangThai = hoSo.TrangThaiHoSo != null ? hoSo.TrangThaiHoSo.TenTrangThai : "Đang xử lý",
                MauHienThi = hoSo.TrangThaiHoSo != null && !string.IsNullOrWhiteSpace(hoSo.TrangThaiHoSo.MauHienThi)
                    ? hoSo.TrangThaiHoSo.MauHienThi
                    : "secondary",
                NoiDungPhanHoi = hoSo.NoiDungPhanHoi,

                HoTen = hoSo.ThiSinh.HoTen,
                NgaySinh = hoSo.ThiSinh.NgaySinh,
                SoCCCDDaChe = CheSoCCCD(hoSo.ThiSinh.SoCCCD),
                SoDienThoaiDaChe = CheSoDienThoai(hoSo.ThiSinh.SoDienThoai),

                DiemTrungBinhCong = bangCap != null ? bangCap.DiemTrungBinhCong : (decimal?)null,
                SoTienLePhi = lePhi != null ? lePhi.SoTien : 30000m,
                TrangThaiThanhToan = lePhi != null && !string.IsNullOrWhiteSpace(lePhi.TrangThaiThanhToan)
                    ? lePhi.TrangThaiThanhToan
                    : "Chưa thanh toán",
                DanhSachNguyenVong = hoSo.NguyenVongDangKies
                    .OrderBy(nv => nv.ThuTuNguyenVong)
                    .Select(nv => new NguyenVongTraCuuItem
                    {
                        ThuTuNguyenVong = nv.ThuTuNguyenVong,
                        MaNganh = nv.NganhDaoTao != null ? nv.NganhDaoTao.MaNganh : string.Empty,
                        TenNganh = nv.NganhDaoTao != null ? nv.NganhDaoTao.TenNganh : string.Empty,
                        TrinhDoDaoTao = nv.NganhDaoTao != null ? nv.NganhDaoTao.TrinhDoDaoTao : string.Empty,
                        MaToHop = nv.ToHopXetTuyen != null ? nv.ToHopXetTuyen.MaToHop : string.Empty,
                        TrangThaiNguyenVong = nv.TrangThaiNguyenVong
                    })
                    .ToList()
            };
            return View(viewModel);
        }

        // Hàm hỗ trợ che một phần Số CCCD (ví dụ: 079208001234 -> 0792****1234)
        private static string CheSoCCCD(string soCCCD)
        {
            if (string.IsNullOrWhiteSpace(soCCCD))
            {
                return "Chưa cập nhật";
            }

            string clean = soCCCD.Trim();
            if(clean.Length <= 8)
            {
                return new string('*', clean.Length);
            }

            return clean.Substring(0, 4) + new string('*', clean.Length - 8) + clean.Substring(clean.Length - 4);
        }

        // Hàm hỗ trợ che một phần Số điện thoại (ví dụ: 0912345678 -> 0912****678)
        private static string CheSoDienThoai(string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                return "Chưa cập nhật";
            }
            string clean = soDienThoai.Trim();
            if (clean.Length <= 7)
            {
                return new string('*', clean.Length);
            }
            return clean.Substring(0, 4) + new string('*', clean.Length - 7) + clean.Substring(clean.Length - 3);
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

    public class  TraCuuKetQuaViewModel
    {
        public string MaHoSo { get; set; }
        public string TenDot { get; set; }
        public DateTime? NgayNopHoSo { get; set; }
        public string TenTrangThai { get; set; }
        public string MauHienThi { get; set; }
        public string NoiDungPhanHoi { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string SoCCCDDaChe { get; set; }
        public string SoDienThoaiDaChe { get; set; }
        public decimal? DiemTrungBinhCong { get; set; }
        public decimal? SoTienLePhi { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public List<NguyenVongTraCuuItem> DanhSachNguyenVong { get; set; }
    }

    public class NguyenVongTraCuuItem
    {
        public int ThuTuNguyenVong { get; set; }
        public string MaNganh { get; set; }
        public string TenNganh { get; set; }
        public string TrinhDoDaoTao { get; set; }
        public string MaToHop { get; set; }
        public string TrangThaiNguyenVong { get; set; }
    }
}