using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangThuCung.Models
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SDT { get; set; }
        public string DC { get; set; }
        public int SoHoaDonSQL { get; set; } // fn_DemSoHoaDonCuaKhachHang

        // Tính toán Hạng dựa trên số hóa đơn của ông
        public string HangKhachHang
        {
            get
            {
                if (SoHoaDonSQL >= 5) return "Kim Cương";
                if (SoHoaDonSQL >= 3) return "Vàng";
                if (SoHoaDonSQL >= 1) return "Thành Viên";
                return "Mới";
            }
        }
        //dung cho xu ly mau sac cua hang khach hang
        public string HexMauHang
        {
            get
            {

                switch (HangKhachHang)
                {
                    case "Kim Cương": return "#E2E8F0";
                    case "Vàng": return "#FEF3C7";
                    case "Thành Viên": return "#DBEAFE";
                    default: return "#FFFFFF";
                }
            }
        }
    }
}
