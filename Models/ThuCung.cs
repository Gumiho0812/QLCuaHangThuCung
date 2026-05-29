using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangThuCung.Models
{
    public class ThuCung
    {
        public string MaTC { get; set; }
        public string MaLTC { get; set; }
        public string TenTC { get; set; }
        public string Giong { get; set; }
        public int Tuoi { get; set; }
        public string MauSac { get; set; }
        public decimal Gia { get; set; }
        public string TrangThai { get; set; } // 'Còn hàng' hoặc 'Đã bán'
    }
}
