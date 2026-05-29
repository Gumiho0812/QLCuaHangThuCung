using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangThuCung.Models
{
    public class LoaiSanPham
    {
        public string MaLSP { get; set; }
        public string TenLSP { get; set; }
        public string MaLSP_TenLSP => $"{MaLSP} - {TenLSP}";

    }
}
