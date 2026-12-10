using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using WEBTUYENSINH_BACHNGHE.Filters;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    [RbacAuthorize("Dashboard_BaoCao_KPI", PermissionAction.View)]
    public class DashboardController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        [HttpGet]
        public ActionResult Index(int? dotTuyenSinhId)
        {
            var dsDot = db.Set<DotTuyenSinh>()
                          .OrderByDescending(d => d.NamHoc)
                          .ThenByDescending(d => d.DotTuyenSinhID)
                          .ToList();

            ViewBag.DotTuyenSinhList = new SelectList(dsDot, "DotTuyenSinhID", "TenDot", dotTuyenSinhId);

            var vm = new DashboardKpiViewModel
            {
                DotTuyenSinhID = dotTuyenSinhId,
                TenDotHienThi = dotTuyenSinhId.HasValue
                    ? (dsDot.FirstOrDefault(d => d.DotTuyenSinhID == dotTuyenSinhId.Value)?.TenDot ?? "Đợt đã chọn")
                    : "Tất cả các đợt tuyển sinh"
            };

            // =========================================================================
            // NHÓM (a): TỔNG HỒ SƠ THEO TRẠNG THÁI & ĐỢT TUYỂN SINH (+ TỶ LỆ CẦN BỔ SUNG)
            // =========================================================================
            var queryHoSo = db.Set<HoSoTuyenSinh>()
                              .Include(h => h.TrangThaiHoSo)
                              .AsQueryable();

            if (dotTuyenSinhId.HasValue)
            {
                queryHoSo = queryHoSo.Where(h => h.DotTuyenSinhID == dotTuyenSinhId.Value);
            }

            var listHoSo = queryHoSo.ToList();
            vm.TongHoSo = listHoSo.Count;
            vm.SoHoSoCanBoSung = listHoSo.Count(h => h.TrangThaiHoSo != null && h.TrangThaiHoSo.TenTrangThai == "Cần bổ sung");
            vm.TyLeCanBoSung = vm.TongHoSo > 0
                ? Math.Round((vm.SoHoSoCanBoSung * 100m) / vm.TongHoSo, 1)
                : 0m;

            var tatCaTrangThai = db.Set<TrangThaiHoSo>().OrderBy(t => t.TrangThaiHoSoID).ToList();
            var colorMap = new Dictionary<string, string>
            {
                { "Mới đăng ký", "#6c757d" },
                { "Chờ duyệt", "#0dcaf0" },
                { "Cần bổ sung", "#ffc107" },
                { "Đã duyệt", "#0d6efd" },
                { "Trúng tuyển", "#198754" },
                { "Từ chối", "#dc3545" }
            };

            foreach (var tt in tatCaTrangThai)
            {
                int count = listHoSo.Count(h => h.TrangThaiHoSoID == tt.TrangThaiHoSoID);
                vm.LabelsTrangThaiHoSo.Add(tt.TenTrangThai);
                vm.DataTrangThaiHoSo.Add(count);
                vm.ColorsTrangThaiHoSo.Add(colorMap.ContainsKey(tt.TenTrangThai) ? colorMap[tt.TenTrangThai] : "#adb5bd");
            }

            // =========================================================================
            // NHÓM (b): TỶ LỆ DUYỆT TRÚNG TUYỂN THEO NGÀNH & THEO THỨ TỰ NV1, NV2, NV3
            // =========================================================================
            var queryNV = db.Set<NguyenVongDangKy>()
                            .Include(nv => nv.NganhDaoTao)
                            .Include(nv => nv.HoSoTuyenSinh)
                            .AsQueryable();

            if (dotTuyenSinhId.HasValue)
            {
                queryNV = queryNV.Where(nv => nv.HoSoTuyenSinh.DotTuyenSinhID == dotTuyenSinhId.Value);
            }

            var nvTrungTuyen = queryNV.Where(nv => nv.TrangThaiNguyenVong == "Trúng tuyển").ToList();
            vm.TongTrungTuyen = nvTrungTuyen.Count;
            vm.TyLeTrungTuyenChung = vm.TongHoSo > 0
                ? Math.Round((vm.TongTrungTuyen * 100m) / vm.TongHoSo, 1)
                : 0m;

            // Thống kê trúng tuyển theo thứ tự nguyện vọng NV1, NV2, NV3
            int doNV1 = nvTrungTuyen.Count(x => x.ThuTuNguyenVong == 1);
            int doNV2 = nvTrungTuyen.Count(x => x.ThuTuNguyenVong == 2);
            int doNV3 = nvTrungTuyen.Count(x => x.ThuTuNguyenVong == 3);
            vm.DataTrungTuyenTheoNV = new List<int> { doNV1, doNV2, doNV3 };

            // Top 8 ngành có số lượng trúng tuyển hoặc đăng ký cao nhất để vẽ biểu đồ cột kép
            var topNganhStats = db.Set<NganhDaoTao>()
                .Where(n => n.TrangThai == "Đang tuyển sinh")
                .ToList()
                .Select(n => new
                {
                    TenRutGon = $"{n.MaNganh} - {n.TenNganh}",
                    ChiTieu = n.ChiTieuTuyenSinh ?? 0,
                    SoTrungTuyen = nvTrungTuyen.Count(x => x.NganhID == n.NganhID),
                    TongDangKy = queryNV.Count(x => x.NganhID == n.NganhID)
                })
                .OrderByDescending(x => x.SoTrungTuyen)
                .ThenByDescending(x => x.TongDangKy)
                .Take(8)
                .ToList();

            foreach (var ng in topNganhStats)
            {
                vm.LabelsTopNganh.Add(ng.TenRutGon);
                vm.DataChiTieuNganh.Add(ng.ChiTieu);
                vm.DataTrungTuyenNganh.Add(ng.SoTrungTuyen);
            }

            // =========================================================================
            // NHÓM (c): THỐNG KÊ THẮC MẮC THEO 5 NHÃN NLP & THEO THỜI GIAN
            // =========================================================================
            var listTinNhanUser = db.Set<TinNhanChiTiet>()
                                    .Include(t => t.NhanPhanLoaiNLP)
                                    .Where(t => t.NguoiGui == "User" && t.NoiDungCauHoi != null)
                                    .ToList();

            vm.TongCauHoiChat = listTinNhanUser.Count;
            vm.SoCauFallback = listTinNhanUser.Count(t => (t.DoTinCaiNLP ?? 0.0) < 0.60);

            var dsNhan = db.Set<NhanPhanLoaiNLP>().OrderBy(n => n.NhanNLPID).ToList();
            foreach (var nhan in dsNhan)
            {
                vm.LabelsNhanNLP.Add(nhan.TenNhan);
                vm.DataNhanNLP.Add(listTinNhanUser.Count(t => t.NhanNLPID == nhan.NhanNLPID));
            }

            // Thống kê lượng câu hỏi theo ngày (7 ngày gần nhất có phát sinh dữ liệu)
            var chatTheoNgay = listTinNhanUser
                .GroupBy(t => t.ThoiGianGui.Date)
                .OrderByDescending(g => g.Key)
                .Take(7)
                .OrderBy(g => g.Key)
                .ToList();

            foreach (var grp in chatTheoNgay)
            {
                vm.LabelsNgayChat.Add(grp.Key.ToString("dd/MM/yyyy"));
                vm.DataChatTheoNgay.Add(grp.Count());
            }

            // =========================================================================
            // NHÓM (d): TỶ LỆ PHÂN LOẠI ĐÚNG / SAI TỪ BẢNG LichSuDanhGiaAI
            // =========================================================================
            var listDanhGia = db.Set<LichSuDanhGiaAI>().ToList();
            vm.TongDaKiemDuyetAI = listDanhGia.Count;
            vm.SoPhanLoaiDung = listDanhGia.Count(d => d.KetQuaDungSai == true);
            vm.SoPhanLoaiSai = listDanhGia.Count(d => d.KetQuaDungSai == false);
            vm.TyLeChinhXacThucTe = vm.TongDaKiemDuyetAI > 0
                ? Math.Round((vm.SoPhanLoaiDung * 100m) / vm.TongDaKiemDuyetAI, 1)
                : 0m;

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}