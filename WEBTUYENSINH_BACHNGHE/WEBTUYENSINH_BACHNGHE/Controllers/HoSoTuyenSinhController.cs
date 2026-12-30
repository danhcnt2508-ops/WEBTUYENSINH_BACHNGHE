using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.IO;
using System.Globalization;
using WEBTUYENSINH_BACHNGHE.Filters;
using WEBTUYENSINH_BACHNGHE.Helpers;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class HoSoTuyenSinhController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        private const int MaxMinhChungSizeBytes = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedMinhChungExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };

        // =========================================================================
        // HÀM HỖ TRỢ: KIỂM TRA THÍ SINH ĐÃ NỘP HỒ SƠ Ở ĐỢT NÀO CHƯA (13.12.26)
        // =========================================================================
        private HoSoTuyenSinh LayHoSoHienCoCuaThiSinh(int thiSinhId)
        {
            return db.Set<HoSoTuyenSinh>()
                     .Include(h => h.DotTuyenSinh)
                     .Include(h => h.TrangThaiHoSo)
                     .Where(h => h.ThiSinhID == thiSinhId
                              && h.TrangThaiHoSo.TenTrangThai != "Từ chối"
                              && h.TrangThaiHoSo.TenTrangThai != "Hủy")
                     .OrderByDescending(h => h.NgayNopHoSo)
                     .FirstOrDefault();
        }

        // =========================================================================
        // HÀM HỖ TRỢ: KIỂM TRA ĐỊNH DẠNG & DUNG LƯỢNG TỆP MINH CHỨNG (<= 5MB)
        // =========================================================================
        private bool ValidateUploadedFile(HttpPostedFileBase file, string tenLoaiFile, out string errorMessage)
        {
            errorMessage = null;
            if (file == null || file.ContentLength == 0)
            {
                return false;
            }
            
            string ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            bool validExt = !string.IsNullOrEmpty(ext) && AllowedMinhChungExtensions.Contains(ext);
            bool validSize = file.ContentLength <= MaxMinhChungSizeBytes;

            if (!validExt || !validSize)
            {
                errorMessage = $"Tệp [{tenLoaiFile}] không hợp lệ. Hệ thống chỉ chấp nhận định dạng .jpg, .png, .pdf và dung lượng tối đa 5MB cho mỗi tệp minh chứng.";
                return false;
            }
            return true;
        }

        // =========================================================================
        // TRANG QUẢN LÝ HỒ SƠ CỦA TÔI (TRUYỀN CỜ KHÓA NÚT NỘP MỚI NẾU ĐÃ CÓ HỒ SƠ)
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("DangKy_HoSo_NguyenVong", PermissionAction.View)]
        public ActionResult HoSoCuaToi()
        {
            if (Session["ThiSinhID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);
            var danhSachHoSo = db.Set<HoSoTuyenSinh>()
                                 .Include(h => h.DotTuyenSinh)
                                 .Include(h => h.TrangThaiHoSo)
                                 .Include(h => h.BangCapDiemSoes)
                                 .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                                 .Include(h => h.NguyenVongDangKies.Select(nv => nv.ToHopXetTuyen))
                                 .Include(h => h.LePhiTuyenSinhs)
                                 .Where(h => h.ThiSinhID == thiSinhId)
                                 .OrderByDescending(h => h.NgayNopHoSo)
                                 .ToList();

            var hoSoHienCo = LayHoSoHienCoCuaThiSinh(thiSinhId);
            ViewBag.DaCoHoSo = (hoSoHienCo != null);
            ViewBag.HoSoHienCo = hoSoHienCo;

            return View(danhSachHoSo);
        }

        // =========================================================================
        // GET: /HoSoTuyenSinh/NopHoSo - CHẶN MỞ FORM NẾU ĐÃ NỘP HỒ SƠ 1 ĐỢT
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("DangKy_HoSo_NguyenVong", PermissionAction.Create)]
        public ActionResult NopHoSo(int? nganhId)
        {
            if (Session["ThiSinhID"] == null)
            {
                TempData["ThongBaoYeuCauDangNhap"] = "Vui lòng Đăng ký tài khoản hoặc Đăng nhập để thực hiện Nộp hồ sơ";
                return RedirectToAction("Index", "Home");
            }

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);

            // Kiểm tra quy tắc 1 thí sinh chỉ nộp tối đa 1 bộ hồ sơ
            var hoSoDaNop = LayHoSoHienCoCuaThiSinh(thiSinhId);
            if (hoSoDaNop != null)
            {
                TempData["ThongBaoTrungHoSo"] = $"Bạn đã nộp hồ sơ mã [{hoSoDaNop.MaHoSo}] tại [{hoSoDaNop.DotTuyenSinh.TenDot}] (Trạng thái: {hoSoDaNop.TrangThaiHoSo.TenTrangThai}). Theo quy chế tuyển sinh, mỗi thí sinh chỉ được nộp 01 bộ hồ sơ và không được đăng ký thêm ở đợt tuyển sinh mới.";
                TempData["HoSoDaNopID"] = hoSoDaNop.HoSoID;
                TempData["MaHoSoDaNop"] = hoSoDaNop.MaHoSo;
                TempData["TrangThaiHoSoDaNop"] = hoSoDaNop.TrangThaiHoSo.TenTrangThai;
                return RedirectToAction("HoSoCuaToi");
            }

            // Nạp danh mục cho form nộp hồ sơ mới
            ViewBag.DotTuyenSinhList = new SelectList(
                db.Set<DotTuyenSinh>().Where(d => d.TrangThai == "Đang mở").ToList(),
                "DotTuyenSinhID", "TenDot");

            ViewBag.NganhList = new SelectList(
                db.Set<NganhDaoTao>().Where(n => n.TrangThai == "Đang tuyển sinh")
                  .OrderBy(n => n.TrinhDoDaoTao).ThenBy(n => n.TenNganh)
                  .Select(n => new { n.NganhID, TenHienThi = n.MaNganh + " - " + n.TenNganh + " (" + n.TrinhDoDaoTao + ")" })
                  .ToList(),
                "NganhID", "TenHienThi", nganhId);

            ViewBag.ToHopList = new SelectList(
                db.Set<ToHopXetTuyen>().ToList(),
                "ToHopID", "MaToHop");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("DangKy_HoSo_NguyenVong", PermissionAction.Create)]
        public ActionResult NopHoSo(
            int DotTuyenSinhID,
            int[] NganhID,
            int[] ToHopID,
            string LoaiBangCap,
            string DiemTBMMon1,
            string DiemTBMMon2,
            string DiemTBMMon3,
            HttpPostedFileBase FileHocBa,
            HttpPostedFileBase FileCCCDTruoc,
            HttpPostedFileBase FileCCCDSau,
            HttpPostedFileBase FileBangTotNghiep)
        {
            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            //cập nhật 13.12.26
            if (Session["ThiSinhID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);

            // Chặn tuyệt đối trường hợp thí sinh gửi request POST trực tiếp để tạo hồ sơ thứ 2
            var hoSoDaNop = LayHoSoHienCoCuaThiSinh(thiSinhId);
            if (hoSoDaNop != null)
            {
                TempData["ThongBaoTrungHoSo"] = $"Không thể lưu hồ sơ mới! Bạn đã có hồ sơ mã [{hoSoDaNop.MaHoSo}] nộp tại [{hoSoDaNop.DotTuyenSinh.TenDot}] (Trạng thái: {hoSoDaNop.TrangThaiHoSo.TenTrangThai}).";
                TempData["HoSoDaNopID"] = hoSoDaNop.HoSoID;
                TempData["MaHoSoDaNop"] = hoSoDaNop.MaHoSo;
                TempData["TrangThaiHoSoDaNop"] = hoSoDaNop.TrangThaiHoSo.TenTrangThai;
                return RedirectToAction("HoSoCuaToi");
            }


            // 1. Kiểm tra ràng buộc tối đa 1 hồ sơ / 1 đợt tuyển sinh
            bool daNopDotNay = db.Set<HoSoTuyenSinh>()
                                 .Any(h => h.ThiSinhID == thiSinhId && h.DotTuyenSinhID == DotTuyenSinhID);
            if (daNopDotNay)
            {
                ModelState.AddModelError("", "Bạn đã nộp hồ sơ cho đợt tuyển sinh này rồi. Mỗi đợt chỉ được nộp 01 bộ hồ sơ.");
                LoadDropdownDanhMuc();
                return View();
            }

            // 2a.Kiểm tra biên tối đa 03 nguyện vọng và chống trùng ngành
            int nganhCount = NganhID != null ? NganhID.Length : 0;
            int toHopCount = ToHopID != null ? ToHopID.Length : 0;
            int maxLen = Math.Max(nganhCount, toHopCount);

            if(nganhCount > 3 || toHopCount > 3)
            {
                ModelState.AddModelError("", "Chỉ được đăng ký tối đa 03 nguyện vọng xét tuyển.");
                LoadDropdownDanhMuc();
                return View();
            }

            var danhSachNVHopLe = new List<(int ThuTu, int NganhId, int ToHopId)>();
            if (NganhID != null && ToHopID != null)
            {
                int pairCount = Math.Min(nganhCount, toHopCount);
                for (int i = 0; i < pairCount; i++)
                {
                    if (NganhID[i] > 0 && ToHopID[i] > 0)
                    {
                        danhSachNVHopLe.Add((i + 1, NganhID[i], ToHopID[i]));
                    }
                    else if (NganhID[i] > 0 || ToHopID[i] > 0)
                    {
                        ModelState.AddModelError("", $"Nguyện vọng thứ {i + 1} chưa chọn đầy đủ cả Ngành đào tạo và Tổ hợp xét tuyển.");
                        LoadDropdownDanhMuc();
                        return View();
                    }
                }
            }

            if (danhSachNVHopLe.Count == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất 01 nguyện vọng xét tuyển (tối đa 03 nguyện vọng).");
                LoadDropdownDanhMuc();
                return View();
            }

            if (danhSachNVHopLe.Count > 3 || maxLen > 3)
            {
                ModelState.AddModelError("", "Mỗi hồ sơ chỉ được đăng ký tối đa 03 nguyện vọng (ThuTuNguyenVong từ 1 đến 3).");
                LoadDropdownDanhMuc();
                return View();
            }

            // 2b.Chặn trùng cặp (NganhID, ToHopID) và trùng NganhID (chỉ rõ số thứ tự NV bị trùng)
            for (int i = 0; i < danhSachNVHopLe.Count; i++)
            {
                for (int j = i + 1; j < danhSachNVHopLe.Count; j++)
                {
                    var nvA = danhSachNVHopLe[i];
                    var nvB = danhSachNVHopLe[j];

                    if (nvA.NganhId == nvB.NganhId && nvA.ToHopId == nvB.ToHopId)
                    {
                        ModelState.AddModelError("", $"Nguyện vọng {nvA.ThuTu} và Nguyện vọng {nvB.ThuTu} đang trùng cùng ngành và tổ hợp xét tuyển. Vui lòng chọn lại.");
                        LoadDropdownDanhMuc();
                        return View();
                    }

                    if (nvA.NganhId == nvB.NganhId)
                    {
                        ModelState.AddModelError("", $"Nguyện vọng {nvA.ThuTu} và Nguyện vọng {nvB.ThuTu} đang trùng cùng một ngành đào tạo. Vui lòng chọn lại.");
                        LoadDropdownDanhMuc();
                        return View();
                    }
                }
            }

            // 2c. Kiểm tra điểm trước khi mở Transaction
            decimal? d1 = ParseDiem(DiemTBMMon1);
            decimal? d2 = ParseDiem(DiemTBMMon2);
            decimal? d3 = LoaiBangCap == "Tốt nghiệp THCS" ? null : ParseDiem(DiemTBMMon3);

            if (!d1.HasValue || !d2.HasValue || (LoaiBangCap != "Tốt nghiệp THCS" && !d3.HasValue)
                || d1.Value < 0 || d1.Value > 10 || d2.Value < 0 || d2.Value > 10
                || (d3.HasValue && (d3.Value < 0 || d3.Value > 10)))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ điểm xét tuyển hợp lệ (từ 0 đến 10).");
                LoadDropdownDanhMuc();
                return View();
            }

            decimal dtb = LoaiBangCap == "Tốt nghiệp THCS"
                ? Math.Round((d1.Value + d2.Value) / 2m, 2)
                : Math.Round((d1.Value + d2.Value + d3.Value) / 3m, 2);

            // 3. Lưu giao dịch toàn vẹn (Transaction)
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var trangThaiMoi = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Mới đăng ký")
                                       ?? db.Set<TrangThaiHoSo>().First();

                    string maHoSoMoi = "HS" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    var hoSo = new HoSoTuyenSinh
                    {
                        MaHoSo = maHoSoMoi,
                        ThiSinhID = thiSinhId,
                        DotTuyenSinhID = DotTuyenSinhID,
                        NgayNopHoSo = DateTime.Now,
                        KieuNopHoSo = "Trực tuyến",
                        TrangThaiHoSoID = trangThaiMoi.TrangThaiHoSoID,
                        GhiChu = "Thí sinh nộp hồ sơ trực tuyến qua Web Portal"
                    };

                    db.Set<HoSoTuyenSinh>().Add(hoSo);
                    db.SaveChanges(); // Sinh HoSoID

                    // 4. Lưu 1-3 Nguyện vọng vào NguyenVongDangKy
                    foreach (var nv in danhSachNVHopLe)
                    {
                        db.Set<NguyenVongDangKy>().Add(new NguyenVongDangKy
                        {
                            HoSoID = hoSo.HoSoID,
                            NganhID = nv.NganhId,
                            ToHopID = nv.ToHopId,
                            ThuTuNguyenVong = nv.ThuTu,
                            TrangThaiNguyenVong = "Chờ duyệt hồ sơ"
                        });
                    }

                    // 5. Tính điểm trung bình & Upload file minh chứng vào ~/Uploads/MinhChung/
                    var bangCap = new BangCapDiemSo
                    {
                        HoSoID = hoSo.HoSoID,
                        LoaiBangCap = LoaiBangCap,
                        DiemTBMMon1 = d1,
                        DiemTBMMon2 = d2,
                        DiemTBMMon3 = d3,
                        DiemTrungBinhCong = dtb,
                        FileHocBaURL = SaveUploadedFile(FileHocBa, maHoSoMoi + "_hocba"),
                        FileCCCDMatTruocURL = SaveUploadedFile(FileCCCDTruoc, maHoSoMoi + "_cccd_truoc"),
                        FileCCCDMatSauURL = SaveUploadedFile(FileCCCDSau, maHoSoMoi + "_cccd_sau"),
                        FileBangTotNghiepURL = SaveUploadedFile(FileBangTotNghiep, maHoSoMoi + "_bang")
                    };
                    db.Set<BangCapDiemSo>().Add(bangCap);

                    // 6. Khởi tạo bản ghi Lệ phí xét tuyển mặc định 30.000 VNĐ
                    db.Set<LePhiTuyenSinh>().Add(new LePhiTuyenSinh
                    {
                        HoSoID = hoSo.HoSoID,
                        SoTien = 30000,
                        PhuongThucThanhToan = "Chuyển khoản",
                        MaGiaoDich = "GD" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        TrangThaiThanhToan = "Chờ xác nhận",
                        NgayThanhToan = null
                    });

                    // 7. Ghi Audit Log vào NhatKyHeThong
                    var thiSinh = db.Set<ThiSinh>().Find(thiSinhId);
                    SecurityHelper.WriteAuditLog(
                        db,
                        taiKhoanId,
                        "INSERT_HOSO",
                        "HoSoTuyenSinh",
                        null,
                        new
                        {
                            MaHoSo = maHoSoMoi,
                            ThiSinh = thiSinh?.HoTen,
                            SoNguyenVong = danhSachNVHopLe.Count,
                            TrangThai = trangThaiMoi.TenTrangThai
                        },
                        Request
                    );

                    db.SaveChanges();
                    transaction.Commit();

                    TempData["Success"] = $"Nộp hồ sơ thành công! Mã hồ sơ của bạn là {maHoSoMoi}.";
                    return RedirectToAction("HoSoCuaToi");
                }
                catch (DbUpdateException dbEx)
                {
                    transaction.Rollback();
                    var sqlEx = dbEx.GetBaseException() as SqlException;
                    if (sqlEx != null && sqlEx.Number == 547)
                    {
                        ModelState.AddModelError("", "Dữ liệu nguyện vọng hoặc thông tin hồ sơ vi phạm ràng buộc hệ thống (CHECK/FOREIGN KEY). Vui lòng kiểm tra lại: chỉ được đăng ký tối đa 03 nguyện vọng (thứ tự 1, 2, 3) và chọn đúng ngành/tổ hợp.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể lưu hồ sơ vào cơ sở dữ liệu: " + (sqlEx?.Message ?? dbEx.Message));
                    }
                    LoadDropdownDanhMuc();
                    return View();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError("", "Lỗi hệ thống khi lưu hồ sơ: " + ex.Message);
                    LoadDropdownDanhMuc();
                    return View();
                }
            }
        }

        // =========================================================================
        // FR-03.2: THÍ SINH CẬP NHẬT ĐIỂM & TẢI BỔ SUNG MINH CHỨNG HỒ SƠ
        // =========================================================================

        [HttpGet]
        [RbacAuthorize("DangKy_HoSo_NguyenVong", PermissionAction.Update)]
        public ActionResult BoSungHoSo(int id)
        {
            if (Session["ThiSinhID"] == null)
            {
                TempData["Error"] = "Chỉ tài khoản Thí sinh mới được thực hiện bổ sung hồ sơ tại màn hình này.";
                return RedirectToAction("DanhSachDuyet");
            }

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);
            var hoSo = db.Set<HoSoTuyenSinh>()
                         .Include(h => h.DotTuyenSinh)
                         .Include(h => h.TrangThaiHoSo)
                         .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                         .Include(h => h.NguyenVongDangKies.Select(nv => nv.ToHopXetTuyen))
                         .Include(h => h.BangCapDiemSoes)
                         .FirstOrDefault(h => h.HoSoID == id && h.ThiSinhID == thiSinhId);

            if (hoSo == null)
            {
                return HttpNotFound();
            }

            string trangThaiHienTai = hoSo.TrangThaiHoSo?.TenTrangThai ?? "";
            if (trangThaiHienTai != "Mới đăng ký" && trangThaiHienTai != "Cần bổ sung")
            {
                TempData["Error"] = $"Hồ sơ {hoSo.MaHoSo} đang ở trạng thái [{trangThaiHienTai}], hệ thống đã khóa chức năng chỉnh sửa minh chứng.";
                return RedirectToAction("HoSoCuaToi");
            }

            return View(hoSo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("DangKy_HoSo_NguyenVong", PermissionAction.Update)]
        public ActionResult BoSungHoSo(
            int hoSoId,
            string LoaiBangCap,
            string DiemTBMMon1,
            string DiemTBMMon2,
            string DiemTBMMon3,
            HttpPostedFileBase FileHocBa,
            HttpPostedFileBase FileCCCDTruoc,
            HttpPostedFileBase FileCCCDSau,
            HttpPostedFileBase FileBangTotNghiep)
        {
            if (Session["ThiSinhID"] == null) return RedirectToAction("Login", "Account");

            int thiSinhId = Convert.ToInt32(Session["ThiSinhID"]);
            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);

            var hoSo = db.Set<HoSoTuyenSinh>()
                         .Include(h => h.TrangThaiHoSo)
                         .Include(h => h.BangCapDiemSoes)
                         .Include(h => h.NguyenVongDangKies)
                         .FirstOrDefault(h => h.HoSoID == hoSoId && h.ThiSinhID == thiSinhId);

            if (hoSo == null) return HttpNotFound();

            string trangThaiCu = hoSo.TrangThaiHoSo?.TenTrangThai ?? "";
            if (trangThaiCu != "Mới đăng ký" && trangThaiCu != "Cần bổ sung")
            {
                TempData["Error"] = $"Hồ sơ {hoSo.MaHoSo} đang ở trạng thái [{trangThaiCu}], không thể cập nhật bổ sung.";
                return RedirectToAction("HoSoCuaToi");
            }

            // Kiểm tra định dạng (.jpg, .jpeg, .png, .pdf) và dung lượng (<= 5MB) cho cả 4 tệp TRƯỚC KHI cập nhật DB
            var danhSachFileKiemTra = new[]
            {
                (File: FileHocBa, Ten: "Học bạ"),
                (File: FileBangTotNghiep, Ten: "Bằng tốt nghiệp / Giấy CNTN"),
                (File: FileCCCDTruoc, Ten: "CCCD Mặt trước"),
                (File: FileCCCDSau, Ten: "CCCD Mặt sau")
            };

            bool coLoiFile = false;
            foreach (var item in danhSachFileKiemTra)
            {
                if (!ValidateUploadedFile(item.File, item.Ten, out string fileError))
                {
                    ModelState.AddModelError("", fileError);
                    coLoiFile = true;
                }
            }

            if (coLoiFile)
            {
                return View(hoSo);
            }

            // Kiểm tra điểm trước khi cập nhật database
            decimal? d1 = ParseDiem(DiemTBMMon1);
            decimal? d2 = ParseDiem(DiemTBMMon2);
            decimal? d3 = LoaiBangCap == "Tốt nghiệp THCS" ? null : ParseDiem(DiemTBMMon3);

            if (!d1.HasValue || !d2.HasValue || (LoaiBangCap != "Tốt nghiệp THCS" && !d3.HasValue)
                || d1.Value < 0 || d1.Value > 10 || d2.Value < 0 || d2.Value > 10
                || (d3.HasValue && (d3.Value < 0 || d3.Value > 10)))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ điểm xét tuyển hợp lệ (từ 0 đến 10).");
                return View(hoSo);
            }

            var bangCap = hoSo.BangCapDiemSoes.FirstOrDefault();

            // 1. Chụp ảnh dữ liệu cũ trước khi cập nhật để ghi Audit Log
            var giaTriCu = new
            {
                MaHoSo = hoSo.MaHoSo,
                TrangThaiHoSo = trangThaiCu,
                LoaiBangCap = bangCap?.LoaiBangCap,
                DiemTBMMon1 = bangCap?.DiemTBMMon1,
                DiemTBMMon2 = bangCap?.DiemTBMMon2,
                DiemTBMMon3 = bangCap?.DiemTBMMon3,
                DiemTrungBinhCong = bangCap?.DiemTrungBinhCong,
                FileHocBaURL = bangCap?.FileHocBaURL,
                FileCCCDMatTruocURL = bangCap?.FileCCCDMatTruocURL,
                FileCCCDMatSauURL = bangCap?.FileCCCDMatSauURL,
                FileBangTotNghiepURL = bangCap?.FileBangTotNghiepURL
            };
            
            // 2. Tính lại Điểm trung bình cộng theo bậc bằng cấp
            decimal dtb = LoaiBangCap == "Tốt nghiệp THCS"
                ? Math.Round((d1.Value + d2.Value) / 2m, 2)
                : Math.Round((d1.Value + d2.Value + d3.Value) / 3m, 2);
            
            if (bangCap == null)
            {
                bangCap = new BangCapDiemSo { HoSoID = hoSo.HoSoID };
                db.Set<BangCapDiemSo>().Add(bangCap);
            }
            
            bangCap.LoaiBangCap = LoaiBangCap;
            bangCap.DiemTBMMon1 = d1;
            bangCap.DiemTBMMon2 = d2;
            bangCap.DiemTBMMon3 = d3;
            bangCap.DiemTrungBinhCong = dtb;


            // Chỉ ghi đè đường dẫn file nếu thí sinh có tải tệp mới lên
            string newHocBa = SaveUploadedFile(FileHocBa, hoSo.MaHoSo + "_hocba_bs");
            string newCccdTruoc = SaveUploadedFile(FileCCCDTruoc, hoSo.MaHoSo + "_cccd_truoc_bs");
            string newCccdSau = SaveUploadedFile(FileCCCDSau, hoSo.MaHoSo + "_cccd_sau_bs");
            string newBang = SaveUploadedFile(FileBangTotNghiep, hoSo.MaHoSo + "_bang_bs");

            if (!string.IsNullOrEmpty(newHocBa)) bangCap.FileHocBaURL = newHocBa;
            if (!string.IsNullOrEmpty(newCccdTruoc)) bangCap.FileCCCDMatTruocURL = newCccdTruoc;
            if (!string.IsNullOrEmpty(newCccdSau)) bangCap.FileCCCDMatSauURL = newCccdSau;
            if (!string.IsNullOrEmpty(newBang)) bangCap.FileBangTotNghiepURL = newBang;

            // 3. Tự động chuyển trạng thái hồ sơ sang "Chờ duyệt" để cán bộ thẩm định lại
            var trangThaiChoDuyet = db.Set<TrangThaiHoSo>().FirstOrDefault(t => t.TenTrangThai == "Chờ duyệt");
            if (trangThaiChoDuyet != null)
            {
                hoSo.TrangThaiHoSoID = trangThaiChoDuyet.TrangThaiHoSoID;
            }
            hoSo.GhiChu = $"Thí sinh đã bổ sung hồ sơ trực tuyến lúc {DateTime.Now:dd/MM/yyyy HH:mm}";

            foreach (var nv in hoSo.NguyenVongDangKies)
            {
                nv.TrangThaiNguyenVong = "Chờ duyệt hồ sơ";
            }

            // 4. Chụp ảnh dữ liệu MỚI và ghi Audit Log vào NhatKyHeThong
            var giaTriMoi = new
            {
                MaHoSo = hoSo.MaHoSo,
                TrangThaiHoSo = trangThaiChoDuyet?.TenTrangThai ?? "Chờ duyệt",
                LoaiBangCap = bangCap.LoaiBangCap,
                DiemTBMMon1 = bangCap.DiemTBMMon1,
                DiemTBMMon2 = bangCap.DiemTBMMon2,
                DiemTBMMon3 = bangCap.DiemTBMMon3,
                DiemTrungBinhCong = bangCap.DiemTrungBinhCong,
                FileHocBaURL = bangCap.FileHocBaURL,
                FileCCCDMatTruocURL = bangCap.FileCCCDMatTruocURL,
                FileCCCDMatSauURL = bangCap.FileCCCDMatSauURL,
                FileBangTotNghiepURL = bangCap.FileBangTotNghiepURL
            };

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                "BOSUNG_HOSO",
                "HoSoTuyenSinh",
                giaTriCu,
                giaTriMoi,
                Request
            );

            db.SaveChanges();

            TempData["Success"] = $"Đã cập nhật minh chứng cho hồ sơ {hoSo.MaHoSo} và chuyển sang trạng thái [Chờ duyệt] để cán bộ kiểm tra lại.";
            return RedirectToAction("HoSoCuaToi");
        }


        // =========================================================================
        // FR-03.3: CÁN BỘ DUYỆT HỒ SƠ (XEM DANH SÁCH, XEM CHI TIẾT, CẬP NHẬT TRẠNG THÁI) - phân trang
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("ThamDinh_Duyet_HoSo", PermissionAction.View)]
        public ActionResult DanhSachDuyet(int? dotTuyenSinhId, int? trangThaiId, string keyword, int page = 1)
        {
            const int pageSize = 6;
            if (page < 1) page = 1;

            var query = db.Set<HoSoTuyenSinh>()
                          .Include(h => h.ThiSinh)
                          .Include(h => h.DotTuyenSinh)
                          .Include(h => h.TrangThaiHoSo)
                          .Include(h => h.BangCapDiemSoes)
                          .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                          .Include(h => h.LePhiTuyenSinhs)
                          .AsQueryable();

            if (dotTuyenSinhId.HasValue)
            {
                query = query.Where(h => h.DotTuyenSinhID == dotTuyenSinhId.Value);
            }

            if (trangThaiId.HasValue)
            {
                query = query.Where(h => h.TrangThaiHoSoID == trangThaiId.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(h =>
                    h.MaHoSo.Contains(kw) ||
                    h.ThiSinh.HoTen.Contains(kw) ||
                    h.ThiSinh.SoCCCD.Contains(kw) ||
                    h.ThiSinh.SoDienThoai.Contains(kw));
            }

            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var danhSach = query.OrderByDescending(h => h.NgayNopHoSo)
                                .ThenByDescending(h => h.HoSoID)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            ViewBag.DotTuyenSinhList = new SelectList(
                db.Set<DotTuyenSinh>().OrderByDescending(d => d.NamHoc).ThenByDescending(d => d.DotTuyenSinhID).ToList(),
                "DotTuyenSinhID", "TenDot", dotTuyenSinhId);

            ViewBag.TrangThaiList = new SelectList(
                db.Set<TrangThaiHoSo>().OrderBy(t => t.TrangThaiHoSoID).ToList(),
                "TrangThaiHoSoID", "TenTrangThai", trangThaiId);

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.PageSize = pageSize;

            return View(danhSach);
        }

        // =========================================================================
        // FR-03.4: CHI TIẾT DUYỆT HỒ SƠ 
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("ThamDinh_Duyet_HoSo", PermissionAction.View)]
        public ActionResult ChiTietDuyet(int id)
        {
            var hoSo = db.Set<HoSoTuyenSinh>()
                         .Include(h => h.ThiSinh)
                         .Include(h => h.DotTuyenSinh)
                         .Include(h => h.TrangThaiHoSo)
                         .Include(h => h.CanBo)
                         .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                         .Include(h => h.NguyenVongDangKies.Select(nv => nv.ToHopXetTuyen))
                         .Include(h => h.BangCapDiemSoes)
                         .Include(h => h.LePhiTuyenSinhs)
                         .FirstOrDefault(h => h.HoSoID == id);

            if (hoSo == null) return HttpNotFound();

            ViewBag.TrangThaiList = new SelectList(db.Set<TrangThaiHoSo>().ToList(), "TrangThaiHoSoID", "TenTrangThai", hoSo.TrangThaiHoSoID);
            return View(hoSo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("ThamDinh_Duyet_HoSo", PermissionAction.Update)]
        public ActionResult CapNhatTrangThaiDuyet(
            int hoSoId,
            int trangThaiMoiId,
            int? nguyenVongTrungTuyenId,
            string noiDungPhanHoi,
            bool xacNhanDaDongLePhi = false)
        {
            var hoSo = db.Set<HoSoTuyenSinh>()
                         .Include(h => h.TrangThaiHoSo)
                         .Include(h => h.NguyenVongDangKies.Select(nv => nv.NganhDaoTao))
                         .Include(h => h.LePhiTuyenSinhs)
                         .FirstOrDefault(h => h.HoSoID == hoSoId);

            if (hoSo == null) return HttpNotFound();

            var trangThaiMoi = db.Set<TrangThaiHoSo>().Find(trangThaiMoiId);
            if (trangThaiMoi == null) return HttpNotFound();

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            int? canBoId = Session["CanBoID"] != null ? (int?)Convert.ToInt32(Session["CanBoID"]) : null;

            // Lưu ảnh chụp trạng thái CŨ trước khi thay đổi để ghi Audit Log
            var snapshotCu = new
            {
                MaHoSo = hoSo.MaHoSo,
                TrangThaiHoSo = hoSo.TrangThaiHoSo?.TenTrangThai,
                NoiDungPhanHoi = hoSo.NoiDungPhanHoi
            };

            string tenTrangThaiCu = hoSo.TrangThaiHoSo?.TenTrangThai ?? "";
            string tenTrangThaiMoi = trangThaiMoi.TenTrangThai;

            // Cập nhật thông tin duyệt trên HoSoTuyenSinh
            hoSo.TrangThaiHoSoID = trangThaiMoiId;
            hoSo.CanBoDuyetID = canBoId;
            hoSo.NgayDuyet = DateTime.Now;
            hoSo.NoiDungPhanHoi = noiDungPhanHoi;

            // Đồng bộ trạng thái từng Nguyện vọng (NV1 - NV3)
            var dsNV = hoSo.NguyenVongDangKies.OrderBy(x => x.ThuTuNguyenVong).ToList();
            if (tenTrangThaiMoi == "Trúng tuyển")
            {
                var nvDo = dsNV.FirstOrDefault(x => x.NguyenVongID == nguyenVongTrungTuyenId) ?? dsNV.FirstOrDefault();
                foreach (var nv in dsNV)
                {
                    if (nvDo != null && nv.NguyenVongID == nvDo.NguyenVongID)
                    {
                        nv.TrangThaiNguyenVong = "Trúng tuyển";
                    }
                    else if (nvDo != null && nv.ThuTuNguyenVong < nvDo.ThuTuNguyenVong)
                    {
                        nv.TrangThaiNguyenVong = "Không đạt điểm chuẩn";
                    }
                    else if (nvDo != null)
                    {
                        nv.TrangThaiNguyenVong = $"Không xét (Đã đỗ NV{nvDo.ThuTuNguyenVong})";
                    }
                }
            }
            else if (tenTrangThaiMoi == "Đã duyệt")
            {
                foreach (var nv in dsNV) nv.TrangThaiNguyenVong = "Chờ xét tuyển";
            }
            else if (tenTrangThaiMoi == "Cần bổ sung")
            {
                foreach (var nv in dsNV) nv.TrangThaiNguyenVong = "Chờ bổ sung hồ sơ";
            }
            else if (tenTrangThaiMoi == "Từ chối")
            {
                foreach (var nv in dsNV) nv.TrangThaiNguyenVong = "Không đủ điều kiện";
            }

            // Xác nhận lệ phí nếu cán bộ tích chọn
            if (xacNhanDaDongLePhi)
            {
                var lePhi = hoSo.LePhiTuyenSinhs.FirstOrDefault();
                if (lePhi != null && lePhi.TrangThaiThanhToan != "Đã thanh toán")
                {
                    lePhi.TrangThaiThanhToan = "Đã thanh toán";
                    lePhi.NgayThanhToan = DateTime.Now;
                }
            }

            // Xác định mã hành động Audit Log chuẩn
            string actionCode = "DUYET_HOSO";
            if (tenTrangThaiMoi == "Cần bổ sung") actionCode = "YEUCAU_BOSUNG";
            else if (tenTrangThaiMoi == "Trúng tuyển") actionCode = "DUYET_XETTUYEN";
            else if (tenTrangThaiMoi == "Từ chối") actionCode = "TUCHOI_HOSO";

            var nvTrung = dsNV.FirstOrDefault(x => x.TrangThaiNguyenVong == "Trúng tuyển");
            var snapshotMoi = new
            {
                MaHoSo = hoSo.MaHoSo,
                TrangThaiHoSo = tenTrangThaiMoi,
                NguyenVongTrungTuyen = nvTrung?.ThuTuNguyenVong,
                MaNganh = nvTrung?.NganhDaoTao?.MaNganh,
                NoiDungPhanHoi = noiDungPhanHoi
            };

            SecurityHelper.WriteAuditLog(
                db,
                taiKhoanId,
                actionCode,
                "HoSoTuyenSinh",
                snapshotCu,
                snapshotMoi,
                Request
            );

            db.SaveChanges();

            TempData["Success"] = $"Đã cập nhật hồ sơ {hoSo.MaHoSo} từ [{tenTrangThaiCu}] sang [{tenTrangThaiMoi}] và ghi nhận vào Nhật ký hệ thống.";
            return RedirectToAction("ChiTietDuyet", new { id = hoSoId });
        }

        private decimal? ParseDiem(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            string normalized = raw.Trim().Replace(",", ".");
            if (decimal.TryParse(
                    normalized,
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture,
                    out decimal value))
            {
                return value;
            }
            return null;
        }

        // =========================================================================
        // HÀM HỖ TRỢ NỘI BỘ
        // =========================================================================

        private void LoadDropdownDanhMuc()
        {
            var dotMo = db.Set<DotTuyenSinh>().Where(d => d.TrangThai == "Đang mở").ToList();
            if (!dotMo.Any()) dotMo = db.Set<DotTuyenSinh>().ToList();

            var dsNganh = db.Set<NganhDaoTao>()
                            .Where(n => n.TrangThai == "Đang tuyển sinh")
                            .OrderBy(n => n.TrinhDoDaoTao)
                            .ThenBy(n => n.TenNganh)
                            .ToList()
                            .Select(n => new
                            {
                                NganhID = n.NganhID,
                                TenHienThi = $"[{n.TrinhDoDaoTao}] {n.MaNganh} - {n.TenNganh} (Chỉ tiêu: {n.ChiTieuTuyenSinh})"
                            }).ToList();

            var dsToHop = db.Set<ToHopXetTuyen>()
                            .ToList()
                            .Select(t => new
                            {
                                ToHopID = t.ToHopID,
                                TenHienThi = $"{t.MaToHop} - {t.TenToHop}"
                            }).ToList();

            ViewBag.DotTuyenSinhList = new SelectList(dotMo, "DotTuyenSinhID", "TenDot");
            ViewBag.NganhList = new SelectList(dsNganh, "NganhID", "TenHienThi");
            ViewBag.ToHopList = new SelectList(dsToHop, "ToHopID", "TenHienThi");
        }

        private string SaveUploadedFile(HttpPostedFileBase file, string filePrefix)
        {
            if (file == null || file.ContentLength == 0) return null;

            string ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !AllowedMinhChungExtensions.Contains(ext)) return null;
            if (file.ContentLength > MaxMinhChungSizeBytes) return null;

            string folderVirtual = "/Uploads/MinhChung/";
            string folderPhysical = Server.MapPath("~" + folderVirtual);
            if (!Directory.Exists(folderPhysical))
            {
                Directory.CreateDirectory(folderPhysical);
            }

            string fileName = $"{filePrefix}_{DateTime.Now:HHmmss}{ext}";
            string fullPath = Path.Combine(folderPhysical, fileName);
            file.SaveAs(fullPath);

            return folderVirtual + fileName;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}