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
    [RbacAuthorize("ThamDinh_Duyet_HoSo", PermissionAction.Update)]
    public class XetTuyenController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        // =========================================================================
        // GET: /XetTuyen/Index?dotTuyenSinhId=...
        // Hiển thị thống kê hồ sơ "Đã duyệt" sẵn sàng xét tuyển & bảng chỉ tiêu ngành
        // =========================================================================
        [HttpGet]
        public ActionResult Index(int? dotTuyenSinhId)
        {
            var dsDot = db.Set<DotTuyenSinh>()
                          .OrderByDescending(d => d.NamHoc)
                          .ThenByDescending(d => d.DotTuyenSinhID)
                          .ToList();

            if (!dsDot.Any())
            {
                ViewBag.Error = "Chưa có dữ liệu Đợt tuyển sinh trong hệ thống.";
                return View(new XetTuyenIndexViewModel());
            }

            // Mặc định chọn đợt đang mở hoặc đợt đầu tiên trong danh sách
            int selectedDotId = dotTuyenSinhId
                                ?? dsDot.FirstOrDefault(d => d.TrangThai == "Đang mở")?.DotTuyenSinhID
                                ?? dsDot.First().DotTuyenSinhID;

            ViewBag.DotTuyenSinhList = new SelectList(dsDot, "DotTuyenSinhID", "TenDot", selectedDotId);

            var model = BuildViewModel(selectedDotId, daChayXetTuyen: false, dsMoiTrungTuyen: null);
            return View(model);
        }

        // =========================================================================
        // POST: /XetTuyen/ChayXetTuyenTuDong
        // Thực thi thuật toán xét tuyển công bằng theo Điểm giảm dần & NV1 -> NV2 -> NV3
        // =========================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChayXetTuyenTuDong(int dotTuyenSinhId)
        {
            var dotTS = db.Set<DotTuyenSinh>().Find(dotTuyenSinhId);
            if (dotTS == null) return HttpNotFound();

            var dsDot = db.Set<DotTuyenSinh>()
                          .OrderByDescending(d => d.NamHoc)
                          .ThenByDescending(d => d.DotTuyenSinhID)
                          .ToList();
            ViewBag.DotTuyenSinhList = new SelectList(dsDot, "DotTuyenSinhID", "TenDot", dotTuyenSinhId);

            var ttDaDuyet = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Đã duyệt");
            var ttTrungTuyen = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Trúng tuyển");
            var ttTuChoi = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Từ chối");

            if (ttDaDuyet == null || ttTrungTuyen == null || ttTuChoi == null)
            {
                TempData["Error"] = "Thiếu cấu hình trạng thái hồ sơ (Đã duyệt / Trúng tuyển / Từ chối) trong CSDL.";
                return RedirectToAction("Index", new { dotTuyenSinhId });
            }

            // Lấy toàn bộ hồ sơ thuộc đợt đang ở trạng thái "Đã duyệt"
            var hoSoSanSang = db.Set<HoSoTuyenSinh>()
                                .Include(h => h.ThiSinh)
                                .Include(h => h.BangCapDiemSoes)
                                .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                                .Include(h => h.NguyenVongDangKies.Select(nv => nv.ToHopXetTuyen))
                                .Where(h => h.DotTuyenSinhID == dotTuyenSinhId && h.TrangThaiHoSoID == ttDaDuyet.TrangThaiHoSoID)
                                .ToList();

            if (!hoSoSanSang.Any())
            {
                TempData["Warning"] = $"Đợt [{dotTS.TenDot}] hiện không có hồ sơ nào ở trạng thái [Đã duyệt] để chạy xét tuyển.";
                return RedirectToAction("Index", new { dotTuyenSinhId });
            }

            // Sắp xếp ứng viên theo Điểm trung bình cộng giảm dần (ưu tiên nộp sớm nếu bằng điểm)
            var ungVienSapXep = hoSoSanSang
                .Select(h => new
                {
                    HoSo = h,
                    DiemXetTuyen = h.BangCapDiemSoes.FirstOrDefault()?.DiemTrungBinhCong ?? 0m
                })
                .OrderByDescending(x => x.DiemXetTuyen)
                .ThenBy(x => x.HoSo.NgayNopHoSo)
                .ToList();

            // Tính chỉ tiêu còn lại thực tế của từng ngành (trừ đi số thí sinh đã trúng tuyển trước đó trong cùng đợt)
            var daTrungTuyenTheoNganh = db.Set<NguyenVongDangKy>()
                .Where(nv => nv.HoSoTuyenSinh.DotTuyenSinhID == dotTuyenSinhId && nv.TrangThaiNguyenVong == "Trúng tuyển")
                .GroupBy(nv => nv.NganhID)
                .ToDictionary(g => g.Key, g => g.Count());

            var chiTieuConLai = db.Set<NganhDaoTao>()
                .ToDictionary(
                    n => n.NganhID,
                    n => Math.Max(0, (n.ChiTieuTuyenSinh ?? 0) - (daTrungTuyenTheoNganh.ContainsKey(n.NganhID) ? daTrungTuyenTheoNganh[n.NganhID] : 0))
                );

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            int? canBoId = Session["CanBoID"] != null ? (int?)Convert.ToInt32(Session["CanBoID"]) : null;

            var danhSachVuaTrungTuyen = new List<KetQuaTrungTuyenItem>();
            int tongSoTruot = 0;

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in ungVienSapXep)
                    {
                        var hoSo = item.HoSo;
                        decimal diem = item.DiemXetTuyen;
                        var dsNV = hoSo.NguyenVongDangKies.OrderBy(nv => nv.ThuTuNguyenVong).ToList();

                        NguyenVongDangKy nvTrungTuyen = null;

                        // Duyệt tuần tự NV1 -> NV2 -> NV3
                        foreach (var nv in dsNV)
                        {
                            if (chiTieuConLai.ContainsKey(nv.NganhID) && chiTieuConLai[nv.NganhID] > 0)
                            {
                                // Trúng tuyển tại nguyện vọng này
                                nvTrungTuyen = nv;
                                chiTieuConLai[nv.NganhID] -= 1;
                                break;
                            }
                        }

                        if (nvTrungTuyen != null)
                        {
                            // Cập nhật trạng thái từng nguyện vọng của thí sinh trúng tuyển
                            foreach (var nv in dsNV)
                            {
                                if (nv.NguyenVongID == nvTrungTuyen.NguyenVongID)
                                {
                                    nv.TrangThaiNguyenVong = "Trúng tuyển";
                                }
                                else if (nv.ThuTuNguyenVong < nvTrungTuyen.ThuTuNguyenVong)
                                {
                                    nv.TrangThaiNguyenVong = "Không đạt điểm chuẩn";
                                }
                                else
                                {
                                    nv.TrangThaiNguyenVong = $"Không xét (Đã đỗ NV{nvTrungTuyen.ThuTuNguyenVong})";
                                }
                            }

                            hoSo.TrangThaiHoSoID = ttTrungTuyen.TrangThaiHoSoID;
                            hoSo.CanBoDuyetID = canBoId;
                            hoSo.NgayDuyet = DateTime.Now;
                            hoSo.NoiDungPhanHoi = $"Chúc mừng thí sinh trúng tuyển NV{nvTrungTuyen.ThuTuNguyenVong} ngành {nvTrungTuyen.NganhDaoTao.TenNganh} ({nvTrungTuyen.NganhDaoTao.TrinhDoDaoTao}) với điểm xét tuyển {diem:0.00}.";

                            danhSachVuaTrungTuyen.Add(new KetQuaTrungTuyenItem
                            {
                                MaHoSo = hoSo.MaHoSo,
                                HoTenThiSinh = hoSo.ThiSinh.HoTen,
                                SoCCCD = hoSo.ThiSinh.SoCCCD,
                                DiemXetTuyen = diem,
                                NguyenVongTrungTuyen = nvTrungTuyen.ThuTuNguyenVong,
                                MaNganh = nvTrungTuyen.NganhDaoTao.MaNganh,
                                TenNganh = nvTrungTuyen.NganhDaoTao.TenNganh,
                                TrinhDoDaoTao = nvTrungTuyen.NganhDaoTao.TrinhDoDaoTao,
                                MaToHop = nvTrungTuyen.ToHopXetTuyen.MaToHop
                            });
                        }
                        else
                        {
                            // Trượt cả 3 nguyện vọng -> Cập nhật trạng thái hồ sơ sang "Từ chối"
                            foreach (var nv in dsNV)
                            {
                                nv.TrangThaiNguyenVong = "Không đạt điểm chuẩn";
                            }

                            hoSo.TrangThaiHoSoID = ttTuChoi.TrangThaiHoSoID;
                            hoSo.CanBoDuyetID = canBoId;
                            hoSo.NgayDuyet = DateTime.Now;
                            hoSo.NoiDungPhanHoi = "Không đạt điểm chuẩn xét tuyển vào các nguyện vọng đã đăng ký trong đợt này.";
                            tongSoTruot++;
                        }
                    }

                    // Ghi vết Audit Log cho toàn bộ phiên chạy xét tuyển tự động
                    SecurityHelper.WriteAuditLog(
                        db,
                        taiKhoanId,
                        "CHAY_XET_TUYEN_TU_DONG",
                        "HoSoTuyenSinh",
                        new
                        {
                            DotTuyenSinhID = dotTuyenSinhId,
                            TenDot = dotTS.TenDot,
                            TongHoSoDuaVaoXet = ungVienSapXep.Count
                        },
                        new
                        {
                            DotTuyenSinhID = dotTuyenSinhId,
                            TongTrungTuyen = danhSachVuaTrungTuyen.Count,
                            TongKhongDat = tongSoTruot,
                            ThoiDiemChay = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        },
                        Request
                    );

                    db.SaveChanges();
                    transaction.Commit();

                    TempData["Success"] = $"Hoàn tất chạy xét tuyển tự động cho [{dotTS.TenDot}]: Đã xét {ungVienSapXep.Count} hồ sơ — Trúng tuyển: {danhSachVuaTrungTuyen.Count} hồ sơ, Không đạt điểm chuẩn: {tongSoTruot} hồ sơ.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = "Lỗi trong quá trình chạy xét tuyển tự động: " + ex.Message;
                    return RedirectToAction("Index", new { dotTuyenSinhId });
                }
            }

            var model = BuildViewModel(dotTuyenSinhId, daChayXetTuyen: true, dsMoiTrungTuyen: danhSachVuaTrungTuyen);
            return View("Index", model);
        }

        // =========================================================================
        // HÀM XÂY DỰNG VIEWMODEL BẢNG CHỈ TIÊU, ĐIỂM CHUẨN & KẾT QUẢ TRÚNG TUYỂN
        // =========================================================================
        private XetTuyenIndexViewModel BuildViewModel(
            int dotTuyenSinhId,
            bool daChayXetTuyen,
            List<KetQuaTrungTuyenItem> dsMoiTrungTuyen)
        {
            var dotTS = db.Set<DotTuyenSinh>().Find(dotTuyenSinhId);
            var ttDaDuyetId = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Đã duyệt")?.TrangThaiHoSoID ?? 0;
            var ttTrungTuyenId = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Trúng tuyển")?.TrangThaiHoSoID ?? 0;

            int tongDaDuyet = db.Set<HoSoTuyenSinh>()
                .Count(h => h.DotTuyenSinhID == dotTuyenSinhId && h.TrangThaiHoSoID == ttDaDuyetId);

            int tongDaTrungTuyen = db.Set<HoSoTuyenSinh>()
                .Count(h => h.DotTuyenSinhID == dotTuyenSinhId && h.TrangThaiHoSoID == ttTrungTuyenId);

            var dsNganh = db.Set<NganhDaoTao>()
                .Where(n => n.TrangThai == "Đang tuyển sinh")
                .OrderBy(n => n.TrinhDoDaoTao)
                .ThenBy(n => n.MaNganh)
                .ToList();

            // Lấy tất cả nguyện vọng trong đợt để tính số đăng ký NV1, số trúng tuyển & điểm chuẩn thực tế
            var allNVTrongDot = db.Set<NguyenVongDangKy>()
                .Include(nv => nv.HoSoTuyenSinh.BangCapDiemSoes)
                .Where(nv => nv.HoSoTuyenSinh.DotTuyenSinhID == dotTuyenSinhId)
                .ToList();

            var bangChiTieu = new List<ChiTieuNganhItem>();
            foreach (var nganh in dsNganh)
            {
                var nvCuaNganh = allNVTrongDot.Where(x => x.NganhID == nganh.NganhID).ToList();
                int soNV1 = nvCuaNganh.Count(x => x.ThuTuNguyenVong == 1);

                var nvDo = nvCuaNganh.Where(x => x.TrangThaiNguyenVong == "Trúng tuyển").ToList();
                int tongDo = nvDo.Count;
                int doDotNay = dsMoiTrungTuyen?.Count(x => x.MaNganh == nganh.MaNganh) ?? 0;

                decimal? diemChuan = null;
                if (nvDo.Any())
                {
                    diemChuan = nvDo
                        .Select(x => x.HoSoTuyenSinh.BangCapDiemSoes.FirstOrDefault()?.DiemTrungBinhCong ?? 0m)
                        .Min();
                }

                bangChiTieu.Add(new ChiTieuNganhItem
                {
                    NganhID = nganh.NganhID,
                    MaNganh = nganh.MaNganh,
                    TenNganh = nganh.TenNganh,
                    TrinhDoDaoTao = nganh.TrinhDoDaoTao,
                    ChiTieuTuyenSinh = nganh.ChiTieuTuyenSinh ?? 0,
                    SoDangKyNV1 = soNV1,
                    SoTrungTuyenTruocDo = Math.Max(0, tongDo - doDotNay),
                    SoTrungTuyenDotChayNay = doDotNay,
                    TongTrungTuyen = tongDo,
                    DiemChuanThucTe = diemChuan
                });
            }

            // Nếu chưa vừa bấm chạy xét tuyển, vẫn hiển thị danh sách thí sinh đã trúng tuyển của đợt này
            var danhSachHienThi = dsMoiTrungTuyen;
            if (danhSachHienThi == null)
            {
                danhSachHienThi = db.Set<NguyenVongDangKy>()
                    .Include(nv => nv.HoSoTuyenSinh.ThiSinh)
                    .Include(nv => nv.HoSoTuyenSinh.BangCapDiemSoes)
                    .Include(nv => nv.NganhDaoTao)
                    .Include(nv => nv.ToHopXetTuyen)
                    .Where(nv => nv.HoSoTuyenSinh.DotTuyenSinhID == dotTuyenSinhId && nv.TrangThaiNguyenVong == "Trúng tuyển")
                    .ToList()
                    .Select(nv => new KetQuaTrungTuyenItem
                    {
                        MaHoSo = nv.HoSoTuyenSinh.MaHoSo,
                        HoTenThiSinh = nv.HoSoTuyenSinh.ThiSinh.HoTen,
                        SoCCCD = nv.HoSoTuyenSinh.ThiSinh.SoCCCD,
                        DiemXetTuyen = nv.HoSoTuyenSinh.BangCapDiemSoes.FirstOrDefault()?.DiemTrungBinhCong ?? 0m,
                        NguyenVongTrungTuyen = nv.ThuTuNguyenVong,
                        MaNganh = nv.NganhDaoTao.MaNganh,
                        TenNganh = nv.NganhDaoTao.TenNganh,
                        TrinhDoDaoTao = nv.NganhDaoTao.TrinhDoDaoTao,
                        MaToHop = nv.ToHopXetTuyen.MaToHop
                    })
                    .OrderBy(x => x.MaNganh)
                    .ThenByDescending(x => x.DiemXetTuyen)
                    .ToList();
            }

            return new XetTuyenIndexViewModel
            {
                DotTuyenSinhID = dotTuyenSinhId,
                TenDotTuyenSinh = dotTS?.TenDot ?? "",
                TongHoSoDaDuyet = tongDaDuyet,
                TongHoSoDaTrungTuyen = tongDaTrungTuyen,
                DaChayXetTuyen = daChayXetTuyen,
                BangChiTieuNganh = bangChiTieu,
                DanhSachTrungTuyen = danhSachHienThi
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}