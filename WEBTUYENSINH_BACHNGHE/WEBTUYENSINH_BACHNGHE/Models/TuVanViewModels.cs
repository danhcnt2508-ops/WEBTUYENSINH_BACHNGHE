using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEBTUYENSINH_BACHNGHE.Models
{
    // DTO hứng dữ liệu JSON trả về từ FastAPI POST http://localhost:8000/predict
    public class FastApiPredictResponse
    {
        public string ma_nhan_nlp { get; set; }
        public double do_tin_cai { get; set; }
        public bool can_chuyen_can_bo { get; set; }
        public string model_version { get; set; }
    }

    // ViewModel hiển thị danh sách tin nhắn cần Cán bộ Tư vấn kiểm duyệt Đúng / Sai
    public class KiemDuyetNlpItemViewModel
    {
        public int TinNhanID { get; set; }
        public string MaPhien { get; set; }
        public string KenhTuVan { get; set; }
        public string HoTenNguoiHoi { get; set; }
        public string NoiDungCauHoi { get; set; }
        public string NoiDungTraLoi { get; set; }
        public DateTime ThoiGianGui { get; set; }
        public int? NhanNLPID { get; set; }
        public string MaNhanDuDoan { get; set; }
        public string TenNhanDuDoan { get; set; }
        public double? DoTinCaiNLP { get; set; }

        // Trạng thái đã đánh giá trong LichSuDanhGiaAI hay chưa
        public bool DaDanhGia { get; set; }
        public bool? KetQuaDungSai { get; set; }
        public string TenNhanThucTe { get; set; }
    }
}