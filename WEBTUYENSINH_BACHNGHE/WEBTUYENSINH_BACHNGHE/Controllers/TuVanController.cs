using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Data.Entity.Validation;
using WEBTUYENSINH_BACHNGHE.Filters;
using WEBTUYENSINH_BACHNGHE.Helpers;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Controllers
{
    public class TuVanController : Controller
    {
        private readonly WEBTUYENSINH_BACHNGHEEntities db = new WEBTUYENSINH_BACHNGHEEntities();

        // Dùng chung 1 instance HttpClient duy nhất (tránh cạn kiệt Socket) với Timeout 5 giây
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:8000/"),
            Timeout = TimeSpan.FromSeconds(5)
        };

        private const string FALLBACK_MESSAGE = "Chưa đủ thông tin trong tài liệu hiện có, vui lòng chuyển cán bộ tuyển sinh";

        // =========================================================================
        // 1. GIAO DIỆN KHUNG CHAT TƯ VẤN TUYỂN SINH (CHO PHÉP KHÁCH & THÍ SINH)
        // =========================================================================
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Index()
        {
            // Khôi phục lịch sử phiên chat hiện tại nếu người dùng F5 tải lại trang
            string maPhien = Session["CurrentChatSession"] as string;
            var lichSuTinNhan = new List<TinNhanChiTiet>();

            if (!string.IsNullOrEmpty(maPhien))
            {
                var hoiThoai = db.Set<HoiThoaiChat>()
                                 .Include(h => h.TinNhanChiTiets.Select(t => t.NhanPhanLoaiNLP))
                                 .FirstOrDefault(h => h.MaPhien == maPhien);
                if (hoiThoai != null)
                {
                    lichSuTinNhan = hoiThoai.TinNhanChiTiets
                                            .OrderBy(t => t.ThoiGianGui)
                                            .ThenBy(t => t.TinNhanID)
                                            .ToList();
                }
            }

            ViewBag.MaPhien = maPhien;
            return View(lichSuTinNhan);
        }

        // Tạo phiên hội thoại mới
        [HttpPost]
        [AllowAnonymous]
        public ActionResult TaoPhienMoi()
        {
            Session["CurrentChatSession"] = null;
            return Json(new { success = true });
        }

        // =========================================================================
        // 2. ENDPOINT AJAX NHẬN CÂU HỎI -> ẨN DANH PII -> GỌI FASTAPI /predict -> LƯU SQL SERVER
        // =========================================================================
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> GuiCauHoi(string cauHoi)
        {
            if (string.IsNullOrWhiteSpace(cauHoi))
            {
                return Json(new { success = false, message = "Vui lòng nhập nội dung câu hỏi." });
            }

            string cleanQuestion = cauHoi.Trim();
            
            // Ẩn danh dữ liệu cá nhân (PII) trước khi gửi sang FastAPI, sinh câu trả lời và lưu CSDL
            string maskedQuestion = PiiMaskingHelper.MaskPii(cleanQuestion);
            var serializer = new JavaScriptSerializer();

            // Bước 1: Gọi sang Python FastAPI Microservice (POST /predict)
            FastApiPredictResponse aiResult = null;
            bool apiCallSuccess = false;

            try
            {
                var payloadObj = new { text = maskedQuestion };
                string jsonPayload = serializer.Serialize(payloadObj);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync("predict", content);
                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    aiResult = serializer.Deserialize<FastApiPredictResponse>(responseBody);
                    if (aiResult != null && !string.IsNullOrWhiteSpace(aiResult.ma_nhan_nlp))
                    {
                        apiCallSuccess = true;
                    }
                }
            }
            catch (Exception)
            {
                // Bắt mọi lỗi Timeout (5s) hoặc ConnectionRefused khi FastAPI chưa bật -> kích hoạt Fallback an toàn
                apiCallSuccess = false;
            }

            // Bước 2: Ánh xạ động ma_nhan_nlp sang NhanNLPID trong bảng NhanPhanLoaiNLP
            string maNhanDuDoan = apiCallSuccess ? aiResult.ma_nhan_nlp : "Khac_Gop_Y";
            double doTinCai = apiCallSuccess ? Math.Round(aiResult.do_tin_cai, 4) : 0.0000;
            bool canChuyenCanBo = !apiCallSuccess || aiResult.can_chuyen_can_bo || doTinCai < 0.60;
            

            var nhanEntity = db.Set<NhanPhanLoaiNLP>().FirstOrDefault(n => n.MaNhan == maNhanDuDoan)
                             ?? db.Set<NhanPhanLoaiNLP>().FirstOrDefault(n => n.MaNhan == "Khac_Gop_Y");

            // Bước 3: Sinh câu trả lời tự động theo nhóm nhãn & dữ liệu thực tế NganhDaoTao
            string cauTraLoi = SinhCauTraLoiTuDong(maskedQuestion, maNhanDuDoan, canChuyenCanBo);

            // Bước 4: Lưu phiên hội thoại (HoiThoaiChat) và chi tiết tin nhắn (TinNhanChiTiet)
            int? thiSinhId = Session["ThiSinhID"] != null ? (int?)Convert.ToInt32(Session["ThiSinhID"]) : null;
            string maPhien = Session["CurrentChatSession"] as string;
            HoiThoaiChat hoiThoai = null;

            if (!string.IsNullOrEmpty(maPhien))
            {
                hoiThoai = db.Set<HoiThoaiChat>().FirstOrDefault(h => h.MaPhien == maPhien);
            }

            if (hoiThoai == null)
            {
                maPhien = "CHAT-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                hoiThoai = new HoiThoaiChat
                {
                    MaPhien = maPhien,
                    ThiSinhID = thiSinhId,
                    NgayBatDau = DateTime.Now,
                    KenhTuVan = "Web",
                    DanhGiaHaiLong = null
                };
                db.Set<HoiThoaiChat>().Add(hoiThoai);
                db.SaveChanges(); // Sinh HoiThoaiID
                Session["CurrentChatSession"] = maPhien;
            }
            else if (hoiThoai.ThiSinhID == null && thiSinhId.HasValue)
            {
                // Cập nhật ThiSinhID nếu khách vừa đăng nhập giữa phiên chat
                hoiThoai.ThiSinhID = thiSinhId;
            }

            DateTime thoiGianGui = DateTime.Now;
            var tinNhan = new TinNhanChiTiet
            {
                HoiThoaiID = hoiThoai.HoiThoaiID,
                NguoiGui = "User",
                NoiDungCauHoi = maskedQuestion,
                NoiDungTraLoi = cauTraLoi,
                ThoiGianGui = thoiGianGui,
                NhanNLPID = nhanEntity?.NhanNLPID,
                DoTinCaiNLP = doTinCai
            };

            db.Set<TinNhanChiTiet>().Add(tinNhan);
            db.SaveChanges();

            return Json(new
            {
                success = true,
                tinNhanId = tinNhan.TinNhanID,
                maPhien = hoiThoai.MaPhien,
                cauHoi = maskedQuestion,
                cauTraLoi = cauTraLoi,
                maNhan = nhanEntity?.MaNhan ?? maNhanDuDoan,
                tenNhan = nhanEntity?.TenNhan ?? "Khác & Góp ý",
                doTinCai = doTinCai,
                canChuyenCanBo = canChuyenCanBo,
                thoiGian = thoiGianGui.ToString("HH:mm:ss dd/MM/yyyy")
            });
        }

        // Chấm điểm hài lòng cuối phiên chat (1-5 sao)
        [HttpPost]
        [AllowAnonymous]
        public ActionResult DanhGiaPhienChat(int soSao)
        {
            string maPhien = Session["CurrentChatSession"] as string;
            if (string.IsNullOrEmpty(maPhien))
            {
                return Json(new { success = false, message = "Chưa có phiên hội thoại để đánh giá." });
            }

            var hoiThoai = db.Set<HoiThoaiChat>().FirstOrDefault(h => h.MaPhien == maPhien);
            if (hoiThoai == null)
            {
                return Json(new { success = false, message = "Không tìm thấy phiên hội thoại." });
            }

            hoiThoai.DanhGiaHaiLong = Math.Max(1, Math.Min(5, soSao));
            db.SaveChanges();

            return Json(new { success = true, message = $"Cảm ơn bạn đã đánh giá {hoiThoai.DanhGiaHaiLong} sao!" });
        }

        // =========================================================================
        // 3. TRANG KIỂM DUYỆT PHÂN LOẠI NLP DÀNH CHO CÁN BỘ TƯ VẤN (LichSuDanhGiaAI)
        // =========================================================================
        [HttpGet]
        [RbacAuthorize("Chat_TuVan_NLP", PermissionAction.View)]
        public ActionResult QuanLyPhanLoai(int? nhanNlpId, string trangThaiDuyet, string keyword, int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var query = db.Set<TinNhanChiTiet>()
                          .Include(t => t.HoiThoaiChat.ThiSinh)
                          .Include(t => t.NhanPhanLoaiNLP)
                          .Where(t => t.NguoiGui == "User" && t.NoiDungCauHoi != null)
                          .AsQueryable();

            if (nhanNlpId.HasValue)
            {
                query = query.Where(t => t.NhanNLPID == nhanNlpId.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(t => t.NoiDungCauHoi.Contains(kw) || t.HoiThoaiChat.MaPhien.Contains(kw));
            }

            // Lấy danh sách đánh giá hiện có từ LichSuDanhGiaAI
            var danhGiaDict = db.Set<LichSuDanhGiaAI>()
                                .GroupBy(d => d.TinNhanID)
                                .ToDictionary(
                                    g => g.Key,
                                    g => g.OrderByDescending(x => x.DanhGiaID).FirstOrDefault()
                                );

            var allTinNhan = query.OrderByDescending(t => t.ThoiGianGui)
                                  .ThenByDescending(t => t.TinNhanID)
                                  .ToList();

            var nhanDict = db.Set<NhanPhanLoaiNLP>().ToDictionary(n => n.NhanNLPID, n => n.TenNhan);

            var viewModels = allTinNhan.Select(t =>
            {
                LichSuDanhGiaAI dg = danhGiaDict.ContainsKey(t.TinNhanID) ? danhGiaDict[t.TinNhanID] : null;
                string tenNhanThucTe = null;
                if (dg != null && dg.NhanThucTeID.HasValue && nhanDict.ContainsKey(dg.NhanThucTeID.Value))
                {
                    tenNhanThucTe = nhanDict[dg.NhanThucTeID.Value];
                }

                return new KiemDuyetNlpItemViewModel
                {
                    TinNhanID = t.TinNhanID,
                    MaPhien = t.HoiThoaiChat?.MaPhien ?? "-",
                    KenhTuVan = t.HoiThoaiChat?.KenhTuVan ?? "Web",
                    HoTenNguoiHoi = t.HoiThoaiChat?.ThiSinh?.HoTen ?? "Khách vãng lai",
                    NoiDungCauHoi = t.NoiDungCauHoi,
                    NoiDungTraLoi = t.NoiDungTraLoi,
                    ThoiGianGui = t.ThoiGianGui,
                    NhanNLPID = t.NhanNLPID,
                    MaNhanDuDoan = t.NhanPhanLoaiNLP?.MaNhan ?? "Chưa gán",
                    TenNhanDuDoan = t.NhanPhanLoaiNLP?.TenNhan ?? "Chưa xác định",
                    DoTinCaiNLP = t.DoTinCaiNLP,
                    DaDanhGia = dg != null,
                    KetQuaDungSai = dg?.KetQuaDungSai,
                    TenNhanThucTe = tenNhanThucTe
                };
            }).ToList();

            // Lọc theo trạng thái đã đánh giá / chưa đánh giá
            if (trangThaiDuyet == "ChuaDanhGia")
                viewModels = viewModels.Where(x => !x.DaDanhGia).ToList();
            else if (trangThaiDuyet == "DaDanhGia")
                viewModels = viewModels.Where(x => x.DaDanhGia).ToList();
            else if (trangThaiDuyet == "Fallback")
                viewModels = viewModels.Where(x => (x.DoTinCaiNLP ?? 0.0) < 0.60).ToList();

            int totalRecords = viewModels.Count;
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var pagedData = viewModels.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.NhanList = new SelectList(db.Set<NhanPhanLoaiNLP>().ToList(), "NhanNLPID", "TenNhan", nhanNlpId);
            ViewBag.TrangThaiDuyet = trangThaiDuyet;
            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.PageSize = pageSize;

            // Thống kê nhanh trên đầu trang kiểm duyệt
            ViewBag.TongDaKiemDuyet = danhGiaDict.Count;
            ViewBag.TongPhanLoaiDung = danhGiaDict.Values.Count(x => x.KetQuaDungSai == true);
            ViewBag.TongPhanLoaiSai = danhGiaDict.Values.Count(x => x.KetQuaDungSai == false);

            return View(pagedData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RbacAuthorize("Chat_TuVan_NLP", PermissionAction.Update)]
        public ActionResult XacNhanPhanLoai(int tinNhanId, bool ketQuaDungSai, int? nhanThucTeId, string ghiChu)
        {
            var tinNhan = db.Set<TinNhanChiTiet>().Find(tinNhanId);
            if (tinNhan == null) return HttpNotFound();

            int taiKhoanId = Convert.ToInt32(Session["TaiKhoanID"]);
            int? canBoId = Session["CanBoID"] != null ? (int?)Convert.ToInt32(Session["CanBoID"]) : null;

            // Nếu cán bộ xác nhận "Đúng" -> nhãn thực tế chính là nhãn AI đã dự đoán
            int? finalNhanThucTeId = ketQuaDungSai ? tinNhan.NhanNLPID : (nhanThucTeId ?? tinNhan.NhanNLPID);
            string cleanGhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();

            try
            {
                var danhGia = db.Set<LichSuDanhGiaAI>().FirstOrDefault(d => d.TinNhanID == tinNhanId);
                bool isNew = (danhGia == null);

                if (isNew)
                {
                    danhGia = new LichSuDanhGiaAI
                    {
                        TinNhanID = tinNhanId,
                        CanBoID = canBoId,
                        NhanDuDoanID = tinNhan.NhanNLPID,
                        NhanThucTeID = finalNhanThucTeId,
                        KetQuaDungSai = ketQuaDungSai,
                        GhiChu = cleanGhiChu,
                        NgayDanhGia = DateTime.Now
                    };
                }
                else
                {
                    danhGia.CanBoID = canBoId;
                    danhGia.NhanThucTeID = finalNhanThucTeId;
                    danhGia.KetQuaDungSai = ketQuaDungSai;
                    danhGia.GhiChu = cleanGhiChu;
                    danhGia.NgayDanhGia = DateTime.Now;
                }

                // Tự động điền các cột NOT NULL bổ sung nếu entity LichSuDanhGiaAI trong .edmx có định nghĩa
                var propTrangThai = typeof(LichSuDanhGiaAI).GetProperty("TrangThaiPhanHoi");
                if (propTrangThai != null && propTrangThai.CanWrite)
                {
                    propTrangThai.SetValue(danhGia, ketQuaDungSai ? "Đúng" : "Sai");
                }

                var propLoiAoGiac = typeof(LichSuDanhGiaAI).GetProperty("LoiAoGiac");
                if (propLoiAoGiac != null && propLoiAoGiac.CanWrite)
                {
                    propLoiAoGiac.SetValue(danhGia, !ketQuaDungSai);
                }

                var propCauHieuChinh = typeof(LichSuDanhGiaAI).GetProperty("CauTraLoiHieuChinh");
                if (propCauHieuChinh != null && propCauHieuChinh.CanWrite && propCauHieuChinh.GetValue(danhGia) == null)
                {
                    propCauHieuChinh.SetValue(danhGia, cleanGhiChu ?? tinNhan.NoiDungTraLoi);
                }

                if (isNew)
                {
                    db.Set<LichSuDanhGiaAI>().Add(danhGia);
                }

                // Nếu cán bộ sửa lại nhãn đúng -> cập nhật luôn NhanNLPID trên TinNhanChiTiet
                if (!ketQuaDungSai && finalNhanThucTeId.HasValue)
                {
                    tinNhan.NhanNLPID = finalNhanThucTeId.Value;
                }

                SecurityHelper.WriteAuditLog(
                    db,
                    taiKhoanId,
                    "DANHGIA_NLP_AI",
                    "LichSuDanhGiaAI",
                    new { TinNhanID = tinNhanId, NhanDuDoanID = tinNhan.NhanNLPID },
                    new { TinNhanID = tinNhanId, KetQuaDungSai = ketQuaDungSai, NhanThucTeID = finalNhanThucTeId },
                    Request
                );

                db.SaveChanges();

                TempData["Success"] = $"Đã lưu xác nhận kiểm duyệt AI cho tin nhắn #{tinNhanId} ({(ketQuaDungSai ? "Phân loại ĐÚNG" : "Phân loại SAI & đã hiệu chỉnh nhãn")}).";
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Trích xuất chính xác tên bảng, tên cột và thông báo lỗi Validation của EF6
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors.Select(ve => $"[{x.Entry.Entity.GetType().Name}.{ve.PropertyName}]: {ve.ErrorMessage}"))
                    .ToList();

                TempData["Error"] = "Lỗi ràng buộc dữ liệu khi lưu đánh giá AI: " + string.Join(" | ", errorMessages);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi hệ thống khi lưu đánh giá AI: " + (ex.InnerException?.InnerException?.Message ?? ex.Message);
            }

            return RedirectToAction("QuanLyPhanLoai");
        }

        // =========================================================================
        // 4. HÀM SINH CÂU TRẢ LỜI TỰ ĐỘNG THEO NHÃN & DỮ LIỆU THỰC TẾ NganhDaoTao
        // =========================================================================
        private string SinhCauTraLoiTuDong(string cauHoi, string maNhan, bool canChuyenCanBo)
        {
            if (canChuyenCanBo)
            {
                return FALLBACK_MESSAGE;
            }

            string qLower = cauHoi.ToLower();

            // Tìm ngành đào tạo được nhắc tới trong câu hỏi (nếu có)
            var dsNganh = db.Set<NganhDaoTao>()
                            .Where(n => n.TrangThai == "Đang tuyển sinh")
                            .ToList();

            // Lọc theo trình độ nếu thí sinh có nêu rõ Cao đẳng hoặc Trung cấp
            bool hoiCaoDang = qLower.Contains("cao đẳng") || qLower.Contains("cao dang") || qLower.Contains("cđ");
            bool hoiTrungCap = qLower.Contains("trung cấp") || qLower.Contains("trung cap") || qLower.Contains("9+") || qLower.Contains("thcs");

            var nganhKhop = dsNganh
                .Where(n => qLower.Contains(n.TenNganh.ToLower()) || qLower.Contains(n.MaNganh.ToLower()))
                .ToList();

            if (hoiCaoDang && nganhKhop.Any(n => n.TrinhDoDaoTao == "Cao đẳng"))
                nganhKhop = nganhKhop.Where(n => n.TrinhDoDaoTao == "Cao đẳng").ToList();
            else if (hoiTrungCap && nganhKhop.Any(n => n.TrinhDoDaoTao == "Trung cấp"))
                nganhKhop = nganhKhop.Where(n => n.TrinhDoDaoTao == "Trung cấp").ToList();

            switch (maNhan)
            {
                case "Hoc_Phi":
                    if (hoiTrungCap && (qLower.Contains("thcs") || qLower.Contains("9+") || qLower.Contains("nghị định 81") || qLower.Contains("miễn")))
                    {
                        return "[Trợ lý AI - Học phí & Lệ phí]: Học sinh tốt nghiệp THCS học tiếp lên trình độ Trung cấp (hệ 9+) tại Trường Cao đẳng Bách Nghệ TP.HCM được hưởng chính sách MIỄN 100% học phí nghề theo Nghị định 81 của Chính phủ. Lệ phí xét tuyển hồ sơ là 30.000 VNĐ/hồ sơ.";
                    }
                    if (nganhKhop.Any())
                    {
                        var chiTietHP = string.Join("; ", nganhKhop.Select(n =>
                            $"Ngành {n.TenNganh} ({n.TrinhDoDaoTao} - Mã {n.MaNganh}): {(n.HocPhiDuKien ?? 0):N0} VNĐ/năm học"));
                        return $"[Trợ lý AI - Học phí & Lệ phí]: Thông tin học phí dự kiến từ hệ thống đào tạo: {chiTietHP} (đóng theo từng học kỳ). Lệ phí xét tuyển là 30.000 VNĐ/hồ sơ.";
                    }
                    return "[Trợ lý AI - Học phí & Lệ phí]: Học phí dự kiến tại Trường Cao đẳng Bách Nghệ TP.HCM dao động từ 8.500.000 – 10.500.000 VNĐ/năm đối với trình độ Trung cấp (miễn 100% học phí cho học sinh tốt nghiệp THCS theo Nghị định 81) và 11.000.000 – 13.000.000 VNĐ/năm đối với trình độ Cao đẳng. Lệ phí xét tuyển: 30.000 VNĐ/hồ sơ.";

                case "Nganh_Dao_Tao":
                    if (nganhKhop.Any())
                    {
                        var chiTietNganh = string.Join(" | ", nganhKhop.Select(n =>
                            $"Ngành {n.TenNganh} (Mã {n.MaNganh}, trình độ {n.TrinhDoDaoTao}): thời gian đào tạo {n.ThoiGianDaoTao}, chỉ tiêu {n.ChiTieuTuyenSinh} SV, học phí dự kiến {(n.HocPhiDuKien ?? 0):N0} VNĐ/năm. Vị trí việc làm: {n.ViTriViecLam}"));
                        return $"[Trợ lý AI - Ngành nghề đào tạo]: {chiTietNganh}.";
                    }
                    return "[Trợ lý AI - Ngành nghề đào tạo]: Nhà trường hiện tuyển sinh 49 ngành/nghề trọng điểm thuộc 6 nhóm (Cơ khí - Ô tô, Kỹ thuật điện - Tự động hóa, Công nghệ thông tin, Kinh tế - Quản trị, Du lịch - Thẩm mỹ - Thời trang, Ngôn ngữ) với thời gian đào tạo 2.5 năm (Cao đẳng) và 1.5 năm (Trung cấp), tỷ lệ thực hành trên 70%.";

                case "Xet_Tuyen_Ho_So":
                    return "[Trợ lý AI - Xét tuyển & Hồ sơ]: Nhà trường xét tuyển học bạ hoặc điểm thi tốt nghiệp THPT (hệ Cao đẳng) và xét học bạ lớp 9 (hệ Trung cấp 9+). Mỗi thí sinh được đăng ký tối đa 03 nguyện vọng trên 01 bộ hồ sơ trực tuyến gồm: Phiếu đăng ký, Học bạ, Bằng tốt nghiệp (hoặc Giấy CNTN tạm thời) và CCCD 2 mặt.";

                case "Ky_Tuc_Xa_Hoc_Bong":
                    return "[Trợ lý AI - Ký túc xá & Học bổng]: Trường có khu nội trú và hỗ trợ giới thiệu chỗ ở an toàn gần Trụ sở chính Hóc Môn cùng các cơ sở đào tạo cho sinh viên ở xa. Ngoài ra, sinh viên có học lực từ Khá và rèn luyện Tốt trở lên được xét học bổng khuyến khích học tập từng học kỳ và học bổng tài trợ từ doanh nghiệp.";

                default:
                    return "[Trợ lý AI - Hỗ trợ Tuyển sinh]: Cảm ơn bạn đã liên hệ Trường Cao đẳng Bách Nghệ TP.HCM! Bạn có thể đặt câu hỏi cụ thể về ngành đào tạo, mức học phí, hồ sơ xét tuyển hoặc gọi trực tiếp Hotline (028) 37105730 - 076 667 2620 để được hỗ trợ ngay.";
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}