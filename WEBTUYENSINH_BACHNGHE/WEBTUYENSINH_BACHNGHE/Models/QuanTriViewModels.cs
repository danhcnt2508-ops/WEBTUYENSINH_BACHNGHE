using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEBTUYENSINH_BACHNGHE.Models
{
    public class PhanQuyenMatrixViewModel
    {
        public int VaiTroID { get; set; }
        public string TenVaiTro { get; set; }
        public string MoTaVaiTro { get; set; }
        public List<PhanQuyenItemViewModel> DanhSachQuyen { get; set; } = new List<PhanQuyenItemViewModel>();
    }

    public class PhanQuyenItemViewModel
    {
        public int PhanQuyenID { get; set; }
        public string TenManHinhFunction { get; set; }
        public bool QuyenXem { get; set; }
        public bool QuyenThem { get; set; }
        public bool QuyenSua { get; set; }
        public bool QuyenXoa { get; set; }
    }
}