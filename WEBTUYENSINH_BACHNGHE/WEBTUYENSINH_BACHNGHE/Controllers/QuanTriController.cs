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
    public class QuanTriController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        // Mặc định điều hướng về Quản lý Đợt tuyển sinh
        [HttpGet]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.View)]
        public ActionResult Index()
        {
            return RedirectToAction("DotTuyenSinh");
        }

        // =========================================================================
        // 1. QUẢN LÝ ĐỢT TUYỂN SINH (CRUD + ĐỔI TRẠNG THÁI)
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.View)]
        public ActionResult DotTuyenSinh()
        {
            var dsDot = db.Set<DotTuyenSinh>()
                          .OrderByDescending(d => d.NamHoc)
                          .ThenByDescending(d => d.DotTuyenSinhID)
                          .ToList();
            return View(dsDot);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.Update)]
        public ActionResult LuuDotTuyenSinh(
            int DotTuyenSinhID,
            string TenDot,
            int NamHoc,
            DateTime NgayBatDau,
            DateTime NgayKetThuc,
            string TrangThai)
        {
            if (string.IsNullOrWhiteSpace(TenDot))
            {
                TempData["Error"] = "Tên đợt tuyển sinh không được để trống.";
                return RedirectToAction("DotTuyenSinh");
            }

            if (NgayKetThuc < NgayBatDau)
            {
                TempData["Error"] = "Ngày kết thúc phải lớn hơn hoặc bằng Ngày bắt đầu.";
                return RedirectToAction("DotTuyenSinh");
            }

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);

            if (DotTuyenSinhID == 0)
            {
                // Thêm mới Đợt tuyển sinh
                var dotMoi = new DotTuyenSinh
                {
                    TenDot = TenDot.Trim(),
                    NamHoc = NamHoc,
                    NgayBatDau = NgayBatDau,
                    NgayKetThuc = NgayKetThuc,
                    TrangThai = string.IsNullOrWhiteSpace(TrangThai) ? "Sắp mở" : TrangThai
                };

                db.Set<DotTuyenSinh>().Add(dotMoi);
                db.SaveChanges();

                SecurityHelper.WriteAuditLog(
                    db,
                    taiKhoanId,
                    "INSERT_DOT_TUYENSINH",
                    "DotTuyenSinh",
                    null,
                    new
                    {
                        dotMoi.DotTuyenSinhID,
                        dotMoi.TenDot,
                        dotMoi.NamHoc,
                        NgayBatDau = dotMoi.NgayBatDau.ToString("yyyy-MM-dd"),
                        NgayKetThuc = dotMoi.NgayKetThuc.ToString("yyyy-MM-dd"),
                        dotMoi.TrangThai
                    },
                    Request
                );
                db.SaveChanges();

                TempData["Success"] = $"Đã thêm mới đợt tuyển sinh [{dotMoi.TenDot}].";
            }
            else
            {
                // Cập nhật Đợt tuyển sinh hiện có
                var dotCu = db.Set<DotTuyenSinh>().Find(DotTuyenSinhID);
                if (dotCu == null) return HttpNotFound();

                var giaTriCu = new
                {
                    dotCu.DotTuyenSinhID,
                    dotCu.TenDot,
                    dotCu.NamHoc,
                    NgayBatDau = dotCu.NgayBatDau.ToString("yyyy-MM-dd"),
                    NgayKetThuc = dotCu.NgayKetThuc.ToString("yyyy-MM-dd"),
                    dotCu.TrangThai
                };

                dotCu.TenDot = TenDot.Trim();
                dotCu.NamHoc = NamHoc;
                dotCu.NgayBatDau = NgayBatDau;
                dotCu.NgayKetThuc = NgayKetThuc;
                dotCu.TrangThai = TrangThai;

                var giaTriMoi = new
                {
                    dotCu.DotTuyenSinhID,
                    dotCu.TenDot,
                    dotCu.NamHoc,
                    NgayBatDau = dotCu.NgayBatDau.ToString("yyyy-MM-dd"),
                    NgayKetThuc = dotCu.NgayKetThuc.ToString("yyyy-MM-dd"),
                    dotCu.TrangThai
                };

                SecurityHelper.WriteAuditLog(
                    db,
                    taiKhoanId,
                    "UPDATE_DOT_TUYENSINH",
                    "DotTuyenSinh",
                    giaTriCu,
                    giaTriMoi,
                    Request
                );

                db.SaveChanges();
                TempData["Success"] = $"Đã cập nhật thông tin đợt [{dotCu.TenDot}].";
            }

            return RedirectToAction("DotTuyenSinh");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.Update)]
        public ActionResult DoiTrangThaiDot(int id, string trangThaiMoi)
        {
            var dot = db.Set<DotTuyenSinh>().Find(id);
            if (dot == null) return HttpNotFound();

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            var giaTriCu = new { dot.DotTuyenSinhID, dot.TenDot, dot.TrangThai };

            dot.TrangThai = trangThaiMoi;

            var giaTriMoi = new { dot.DotTuyenSinhID, dot.TenDot, dot.TrangThai };

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                "CHANGE_STATUS_DOT",
                "DotTuyenSinh",
                giaTriCu,
                giaTriMoi,
                Request
            );

            db.SaveChanges();
            TempData["Success"] = $"Đã chuyển trạng thái [{dot.TenDot}] sang [{trangThaiMoi}].";
            return RedirectToAction("DotTuyenSinh");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.Delete)]
        public ActionResult XoaDotTuyenSinh(int id)
        {
            var dot = db.Set<DotTuyenSinh>().Find(id);
            if (dot == null) return HttpNotFound();

            bool daCoHoSo = db.Set<HoSoTuyenSinh>().Any(h => h.DotTuyenSinhID == id);
            if (daCoHoSo)
            {
                TempData["Error"] = $"Không thể xóa đợt [{dot.TenDot}] vì đã có hồ sơ thí sinh nộp vào đợt này. Hãy chuyển trạng thái sang [Đã đóng].";
                return RedirectToAction("DotTuyenSinh");
            }

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            var giaTriCu = new { dot.DotTuyenSinhID, dot.TenDot, dot.NamHoc, dot.TrangThai };

            db.Set<DotTuyenSinh>().Remove(dot);

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                "DELETE_DOT_TUYENSINH",
                "DotTuyenSinh",
                giaTriCu,
                null,
                Request
            );

            db.SaveChanges();
            TempData["Success"] = $"Đã xóa đợt tuyển sinh [{giaTriCu.TenDot}].";
            return RedirectToAction("DotTuyenSinh");
        }

        // =========================================================================
        // 2. QUẢN LÝ NGÀNH ĐÀO TẠO (49 NGÀNH - LỌC TRÌNH ĐỘ, SỬA CHỈ TIÊU & HỌC PHÍ)
        // =========================================================================

        //[HttpGet]
        //[RbacAuthorize("QuanTri_DanhMuc", PermissionAction.View)]
        //public ActionResult NganhDaoTao(string trinhDo, string keyword)
        //{
        //    var query = db.Set<NganhDaoTao>().AsQueryable();

        //    if (!string.IsNullOrWhiteSpace(trinhDo))
        //    {
        //        query = query.Where(n => n.TrinhDoDaoTao == trinhDo);
        //    }

        //    if (!string.IsNullOrWhiteSpace(keyword))
        //    {
        //        string kw = keyword.Trim();
        //        query = query.Where(n => n.MaNganh.Contains(kw) || n.TenNganh.Contains(kw));
        //    }

        //    var danhSach = query.OrderBy(n => n.TrinhDoDaoTao)
        //                        .ThenBy(n => n.MaNganh)
        //                        .ToList();

        //    ViewBag.TrinhDo = trinhDo;
        //    ViewBag.Keyword = keyword;
        //    ViewBag.TongNganh = danhSach.Count;
        //    ViewBag.TongChiTieu = danhSach.Sum(n => n.ChiTieuTuyenSinh ?? 0);

        //    return View(danhSach);
        //}

        [HttpGet]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.View)]
        public ActionResult NganhDaoTao(string trinhDo, string keyword, int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var query = db.Set<NganhDaoTao>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(trinhDo))
            {
                query = query.Where(n => n.TrinhDoDaoTao == trinhDo);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(n => n.MaNganh.Contains(kw) || n.TenNganh.Contains(kw));
            }

            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // Tính tổng chỉ tiêu toàn danh mục theo bộ lọc trước khi cắt trang
            ViewBag.TongNganh = totalRecords;
            ViewBag.TongChiTieu = query.Select(n => (int?)n.ChiTieuTuyenSinh).Sum() ?? 0;

            var danhSach = query.OrderBy(n => n.TrinhDoDaoTao)
                                .ThenBy(n => n.MaNganh)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            ViewBag.TrinhDo = trinhDo;
            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.PageSize = pageSize;

            return View(danhSach);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("QuanTri_DanhMuc", PermissionAction.Update)]
        public ActionResult LuuNganhDaoTao(
            int NganhID,
            string MaNganh,
            string TenNganh,
            string TrinhDoDaoTao,
            decimal? HocPhiDuKien,
            string ThoiGianDaoTao,
            int? ChiTieuTuyenSinh,
            string MotaChiTiet,
            string ViTriViecLam,
            string TrangThai)
        {
            string cleanMa = (MaNganh ?? "").Trim();
            string cleanTen = (TenNganh ?? "").Trim();

            if (string.IsNullOrWhiteSpace(cleanMa) || string.IsNullOrWhiteSpace(cleanTen))
            {
                TempData["Error"] = "Mã ngành và Tên ngành đào tạo không được để trống.";
                return RedirectToAction("NganhDaoTao");
            }

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);

            if (NganhID == 0)
            {
                if (db.Set<NganhDaoTao>().Any(n => n.MaNganh == cleanMa))
                {
                    TempData["Error"] = $"Mã ngành [{cleanMa}] đã tồn tại trên hệ thống.";
                    return RedirectToAction("NganhDaoTao");
                }

                var nganhMoi = new NganhDaoTao
                {
                    MaNganh = cleanMa,
                    TenNganh = cleanTen,
                    TrinhDoDaoTao = string.IsNullOrWhiteSpace(TrinhDoDaoTao) ? "Cao đẳng" : TrinhDoDaoTao,
                    HocPhiDuKien = HocPhiDuKien ?? 0,
                    ThoiGianDaoTao = string.IsNullOrWhiteSpace(ThoiGianDaoTao) ? "2.5 năm" : ThoiGianDaoTao.Trim(),
                    ChiTieuTuyenSinh = ChiTieuTuyenSinh ?? 50,
                    MotaChiTiet = string.IsNullOrWhiteSpace(MotaChiTiet) ? null : MotaChiTiet.Trim(),
                    ViTriViecLam = string.IsNullOrWhiteSpace(ViTriViecLam) ? null : ViTriViecLam.Trim(),
                    TrangThai = string.IsNullOrWhiteSpace(TrangThai) ? "Đang tuyển sinh" : TrangThai
                };

                db.Set<NganhDaoTao>().Add(nganhMoi);
                db.SaveChanges();

                SecurityHelper.WriteAuditLog(
                    db,
                    taiKhoanId,
                    "INSERT_NGANH_DAOTAO",
                    "NganhDaoTao",
                    null,
                    new
                    {
                        nganhMoi.NganhID,
                        nganhMoi.MaNganh,
                        nganhMoi.TenNganh,
                        nganhMoi.TrinhDoDaoTao,
                        nganhMoi.HocPhiDuKien,
                        nganhMoi.ChiTieuTuyenSinh,
                        nganhMoi.TrangThai
                    },
                    Request
                );
                db.SaveChanges();

                TempData["Success"] = $"Đã thêm ngành mới: {nganhMoi.MaNganh} - {nganhMoi.TenNganh} ({nganhMoi.TrinhDoDaoTao}).";
            }
            else
            {
                var nganhCu = db.Set<NganhDaoTao>().Find(NganhID);
                if (nganhCu == null) return HttpNotFound();

                if (db.Set<NganhDaoTao>().Any(n => n.MaNganh == cleanMa && n.NganhID != NganhID))
                {
                    TempData["Error"] = $"Mã ngành [{cleanMa}] đã được dùng cho ngành khác.";
                    return RedirectToAction("NganhDaoTao");
                }

                var giaTriCu = new
                {
                    nganhCu.MaNganh,
                    nganhCu.TenNganh,
                    nganhCu.TrinhDoDaoTao,
                    nganhCu.HocPhiDuKien,
                    nganhCu.ThoiGianDaoTao,
                    nganhCu.ChiTieuTuyenSinh,
                    nganhCu.TrangThai
                };

                nganhCu.MaNganh = cleanMa;
                nganhCu.TenNganh = cleanTen;
                nganhCu.TrinhDoDaoTao = TrinhDoDaoTao;
                nganhCu.HocPhiDuKien = HocPhiDuKien;
                nganhCu.ThoiGianDaoTao = (ThoiGianDaoTao ?? "").Trim();
                nganhCu.ChiTieuTuyenSinh = ChiTieuTuyenSinh;
                nganhCu.MotaChiTiet = string.IsNullOrWhiteSpace(MotaChiTiet) ? null : MotaChiTiet.Trim();
                nganhCu.ViTriViecLam = string.IsNullOrWhiteSpace(ViTriViecLam) ? null : ViTriViecLam.Trim();
                nganhCu.TrangThai = TrangThai;

                var giaTriMoi = new
                {
                    nganhCu.MaNganh,
                    nganhCu.TenNganh,
                    nganhCu.TrinhDoDaoTao,
                    nganhCu.HocPhiDuKien,
                    nganhCu.ThoiGianDaoTao,
                    nganhCu.ChiTieuTuyenSinh,
                    nganhCu.TrangThai
                };

                SecurityHelper.WriteAuditLog(
                    db,
                    taiKhoanId,
                    "UPDATE_NGANH_DAOTAO",
                    "NganhDaoTao",
                    giaTriCu,
                    giaTriMoi,
                    Request
                );

                db.SaveChanges();
                TempData["Success"] = $"Đã cập nhật ngành [{nganhCu.MaNganh} - {nganhCu.TenNganh}] (Chỉ tiêu: {nganhCu.ChiTieuTuyenSinh}, Học phí: {nganhCu.HocPhiDuKien:N0} đ).";
            }

            return RedirectToAction("NganhDaoTao");
        }

        // =========================================================================
        // 3. CẤU HÌNH MA TRẬN PHÂN QUYỀN RBAC (PhanQuyenChucNang)
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("PhanQuyen_AuditLog", PermissionAction.Update)]
        public ActionResult PhanQuyenRBAC(int? vaiTroId)
        {
            var dsVaiTro = db.Set<VaiTro>().OrderBy(v => v.VaiTroID).ToList();
            if (!dsVaiTro.Any())
            {
                ViewBag.Error = "Chưa có dữ liệu Vai trò trong bảng VaiTro.";
                return View(new PhanQuyenMatrixViewModel());
            }

            int selectedRoleId = vaiTroId ?? dsVaiTro.First().VaiTroID;
            var vaiTro = dsVaiTro.FirstOrDefault(v => v.VaiTroID == selectedRoleId) ?? dsVaiTro.First();

            // Lấy danh sách toàn bộ mã chức năng chuẩn trong hệ thống để đảm bảo không thiếu dòng nào
            var tatCaChucNang = db.Set<PhanQuyenChucNang>()
                                  .Select(p => p.TenManHinhFunction)
                                  .Distinct()
                                  .OrderBy(f => f)
                                  .ToList();

            var quyenHienTai = db.Set<PhanQuyenChucNang>()
                                 .Where(p => p.VaiTroID == vaiTro.VaiTroID)
                                 .ToList();

            // Tự động bổ sung dòng cấu hình mặc định (false) nếu vai trò chưa có record cho chức năng đó
            bool coBoSung = false;
            foreach (var fn in tatCaChucNang)
            {
                if (!quyenHienTai.Any(q => q.TenManHinhFunction == fn))
                {
                    var moi = new PhanQuyenChucNang
                    {
                        VaiTroID = vaiTro.VaiTroID,
                        TenManHinhFunction = fn,
                        QuyenXem = false,
                        QuyenThem = false,
                        QuyenSua = false,
                        QuyenXoa = false
                    };
                    db.Set<PhanQuyenChucNang>().Add(moi);
                    quyenHienTai.Add(moi);
                    coBoSung = true;
                }
            }
            if (coBoSung) db.SaveChanges();

            ViewBag.VaiTroList = new SelectList(dsVaiTro, "VaiTroID", "TenVaiTro", vaiTro.VaiTroID);

            var model = new PhanQuyenMatrixViewModel
            {
                VaiTroID = vaiTro.VaiTroID,
                TenVaiTro = vaiTro.TenVaiTro,
                MoTaVaiTro = vaiTro.MoTa,
                DanhSachQuyen = quyenHienTai
                    .OrderBy(q => q.TenManHinhFunction)
                    .Select(q => new PhanQuyenItemViewModel
                    {
                        PhanQuyenID = q.PhanQuyenID,
                        TenManHinhFunction = q.TenManHinhFunction,
                        QuyenXem = q.QuyenXem,
                        QuyenThem = q.QuyenThem,
                        QuyenSua = q.QuyenSua,
                        QuyenXoa = q.QuyenXoa
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("PhanQuyen_AuditLog", PermissionAction.Update)]
        public ActionResult PhanQuyenRBAC(PhanQuyenMatrixViewModel model)
        {
            var vaiTro = db.Set<VaiTro>().Find(model.VaiTroID);
            if (vaiTro == null) return HttpNotFound();

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            var quyenTrongDb = db.Set<PhanQuyenChucNang>()
                                 .Where(p => p.VaiTroID == model.VaiTroID)
                                 .ToList();

            var giaTriCu = quyenTrongDb.Select(q => new
            {
                q.TenManHinhFunction,
                q.QuyenXem,
                q.QuyenThem,
                q.QuyenSua,
                q.QuyenXoa
            }).ToList();

            if (model.DanhSachQuyen != null)
            {
                foreach (var item in model.DanhSachQuyen)
                {
                    var entity = quyenTrongDb.FirstOrDefault(q => q.PhanQuyenID == item.PhanQuyenID);
                    if (entity != null)
                    {
                        entity.QuyenXem = item.QuyenXem;
                        entity.QuyenThem = item.QuyenThem;
                        entity.QuyenSua = item.QuyenSua;
                        entity.QuyenXoa = item.QuyenXoa;
                    }
                }
            }

            var giaTriMoi = quyenTrongDb.Select(q => new
            {
                q.TenManHinhFunction,
                q.QuyenXem,
                q.QuyenThem,
                q.QuyenSua,
                q.QuyenXoa
            }).ToList();

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                "UPDATE_RBAC_MATRIX",
                "PhanQuyenChucNang",
                new { VaiTro = vaiTro.TenVaiTro, Quyen = giaTriCu },
                new { VaiTro = vaiTro.TenVaiTro, Quyen = giaTriMoi },
                Request
            );

            db.SaveChanges();

            TempData["Success"] = $"Đã cập nhật ma trận phân quyền RBAC cho vai trò [{vaiTro.TenVaiTro}] và ghi vết Audit Log.";
            return RedirectToAction("PhanQuyenRBAC", new { vaiTroId = model.VaiTroID });
        }

        // =========================================================================
        // 4. GIÁM SÁT NHẬT KÝ HỆ THỐNG (NhatKyHeThong - AUDIT LOG)
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("PhanQuyen_AuditLog", PermissionAction.View)]
        public ActionResult NhatKyAuditLog(string hanhDong, string bangTienHanh, int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var query = db.Set<NhatKyHeThong>()
                          .Include(l => l.TaiKhoan)
                          .AsQueryable();

            if (!string.IsNullOrWhiteSpace(hanhDong))
            {
                string hd = hanhDong.Trim();
                query = query.Where(l => l.HanhDong.Contains(hd));
            }

            if (!string.IsNullOrWhiteSpace(bangTienHanh))
            {
                query = query.Where(l => l.BangTienHanh == bangTienHanh);
            }

            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var logs = query.OrderByDescending(l => l.ThoiGianThucHien)
                            .ThenByDescending(l => l.LogID)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            ViewBag.DanhSachBang = db.Set<NhatKyHeThong>()
                                     .Select(l => l.BangTienHanh)
                                     .Distinct()
                                     .OrderBy(b => b)
                                     .ToList();

            ViewBag.HanhDong = hanhDong;
            ViewBag.BangTienHanh = bangTienHanh;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.PageSize = pageSize;
            return View(logs);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}