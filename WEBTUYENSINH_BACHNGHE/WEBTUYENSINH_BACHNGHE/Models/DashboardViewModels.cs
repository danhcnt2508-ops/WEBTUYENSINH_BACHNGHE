using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEBTUYENSINH_BACHNGHE.Models
{
    public class DashboardKpiViewModel
    {
        public int? DotTuyenSinhID { get; set; }
        public string TenDotHienThi { get; set; }

        // Nhóm (a): Tổng quan hồ sơ & Tỷ lệ cần bổ sung
        public int TongHoSo { get; set; }
        public int SoHoSoCanBoSung { get; set; }
        public decimal TyLeCanBoSung { get; set; }
        public List<string> LabelsTrangThaiHoSo { get; set; } = new List<string>();
        public List<int> DataTrangThaiHoSo { get; set; } = new List<int>();
        public List<string> ColorsTrangThaiHoSo { get; set; } = new List<string>();

        // Nhóm (b): Tỷ lệ duyệt trúng tuyển theo ngành (Top ngành) & theo thứ tự NV1, NV2, NV3
        public int TongTrungTuyen { get; set; }
        public decimal TyLeTrungTuyenChung { get; set; }
        public List<string> LabelsTopNganh { get; set; } = new List<string>();
        public List<int> DataChiTieuNganh { get; set; } = new List<int>();
        public List<int> DataTrungTuyenNganh { get; set; } = new List<int>();
        public List<int> DataTrungTuyenTheoNV { get; set; } = new List<int>(); // [NV1, NV2, NV3]

        // Nhóm (c): Thống kê thắc mắc theo 5 nhãn NLP & theo thời gian
        public int TongCauHoiChat { get; set; }
        public int SoCauFallback { get; set; }
        public List<string> LabelsNhanNLP { get; set; } = new List<string>();
        public List<int> DataNhanNLP { get; set; } = new List<int>();
        public List<string> LabelsNgayChat { get; set; } = new List<string>();
        public List<int> DataChatTheoNgay { get; set; } = new List<int>();

        // Nhóm (d): Tỷ lệ phân loại Đúng / Sai sau khi cán bộ xác nhận từ LichSuDanhGiaAI
        public int TongDaKiemDuyetAI { get; set; }
        public int SoPhanLoaiDung { get; set; }
        public int SoPhanLoaiSai { get; set; }
        public decimal TyLeChinhXacThucTe { get; set; }
    }
}