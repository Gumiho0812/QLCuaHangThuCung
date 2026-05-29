using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public class Admin_TQ_ViewModel : INotifyPropertyChanged
    {
        private string _thongKeDoanhThu = "0 đ";
        private string _tongSoDonHang = "0";
        private string _thuCungSanCo = "0";
        private string _sanPhamSapHetHang = "0";
        private string _tongSoKhachHang = "0";
        private string _tongSoNhanVien = "0";

        public string ThongKeDoanhThu
        {
            get => _thongKeDoanhThu;
            set { _thongKeDoanhThu = value; OnPropertyChanged(); }
        }

        public string TongSoDonHang
        {
            get => _tongSoDonHang;
            set { _tongSoDonHang = value; OnPropertyChanged(); }
        }

        public string ThuCungSanCo
        {
            get => _thuCungSanCo;
            set { _thuCungSanCo = value; OnPropertyChanged(); }
        }

        public string SanPhamSapHetHang
        {
            get => _sanPhamSapHetHang;
            set { _sanPhamSapHetHang = value; OnPropertyChanged(); }
        }

        public string TongSoKhachHang
        {
            get => _tongSoKhachHang;
            set { _tongSoKhachHang = value; OnPropertyChanged(); }
        }

        public string TongSoNhanVien
        {
            get => _tongSoNhanVien;
            set { _tongSoNhanVien = value; OnPropertyChanged(); }
        }

        public Admin_TQ_ViewModel()
        {
            LoadDashboardData();
        }
        public void LoadDashboardData()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (SqlCommand cmdProc = new SqlCommand("sp_KiemTraVaCanhBaoTonKho", conn))
                    {
                        cmdProc.CommandType = CommandType.StoredProcedure;
                        cmdProc.ExecuteNonQuery(); // Kích hoạt chạy Cursor dưới DB để cập nhật dữ liệu tồn kho mới nhất
                    }

                    string query = @"
                        SELECT 
                            (SELECT ISNULL(SUM(TongTien), 0) FROM HOADON) AS DoanhThu,
                            (SELECT COUNT(*) FROM HOADON) AS TotalDonHang,
                            (SELECT COUNT(*) FROM THUCUNG WHERE TrangThai = N'Còn hàng') AS TotalThuCung,
                            (SELECT COUNT(*) FROM SANPHAM WHERE SoLuong < 20) AS TotalSapHet,
                            (SELECT COUNT(*) FROM KHACHHANG) AS TotalKhachHang,
                            (SELECT COUNT(*) FROM NHANVIEN) AS TotalNhanVien;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal doanhThuRaw = Convert.ToDecimal(reader["DoanhThu"]);
                                ThongKeDoanhThu = string.Format("{0:N0} đ", doanhThuRaw);

                                TongSoDonHang = reader["TotalDonHang"].ToString();
                                ThuCungSanCo = reader["TotalThuCung"].ToString();
                                SanPhamSapHetHang = reader["TotalSapHet"].ToString();
                                TongSoKhachHang = reader["TotalKhachHang"].ToString();
                                TongSoNhanVien = reader["TotalNhanVien"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu khi tải Dashboard: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}