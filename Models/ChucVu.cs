using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangThuCung.Models
{
    public class ChucVu
    {
        public string MaCV { get; set; }
        public string TenCV { get; set; }
        public string VaiTro { get; set; }
        public string MaCV_TenCV => $"{MaCV} - {TenCV}";
    }
}
