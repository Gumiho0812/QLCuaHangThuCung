using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangThuCung.Models
{
    public class CuaHang
    {
        public string MaCH { get; set; }
        public string TenCH { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string MaCH_TenCH => $"{MaCH} - {TenCH}";
    }
}
