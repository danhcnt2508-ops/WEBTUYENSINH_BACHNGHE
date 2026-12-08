using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEBTUYENSINH_BACHNGHE.Models
{
    public class XetTuyenIndexViewModel
    {
        public int DotTuyenSinhID { get; set; }
        public string TenDotTuyenSinh { get; set; }
        public int TongHoSoDaDuyet { get; set; }
        public int TongHoSoDaTrungTuyen { get; set; }
        public bool DaChayXetTuyen { get; set; }

        public List<ChiTieuNganhItem> BangChiTieuNganh { get; set; } = new List<ChiTieuNganhItem>();
        public List<KetQuaTrungTuyenItem> DanhSachTrungTuyen { get; set; } = new List<KetQuaTrungTuyenItem>();
    }

    public class ChiTieuNganhItem
    {
        public int NganhID { get; set; }
        public string MaNganh { get; set; }
        public string TenNganh { get; set; }
        public string TrinhDoDaoTao { get; set; }
        public int ChiTieuTuyenSinh { get; set; }
        public int SoDangKyNV1 { get; set; }
        public int SoTrungTuyenTruocDo { get; set; }
        public int SoTrungTuyenDotChayNay { get; set; }
        public int TongTrungTuyen { get; set; }
        public decimal? DiemChuanThucTe { get; set; }
    }

    public class KetQuaTrungTuyenItem
    {
        public string MaHoSo { get; set; }
        public string HoTenThiSinh { get; set; }
        public string SoCCCD { get; set; }
        public decimal DiemXetTuyen { get; set; }
        public int NguyenVongTrungTuyen { get; set; }
        public string MaNganh { get; set; }
        public string TenNganh { get; set; }
        public string TrinhDoDaoTao { get; set; }
        public string MaToHop { get; set; }
    }
}