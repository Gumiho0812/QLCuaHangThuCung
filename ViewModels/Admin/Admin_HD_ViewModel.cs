using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.Views.Admin;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public class Admin_HD_ViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<HoaDonWrapper> _danhSachHoaDon;
        public ObservableCollection<HoaDonWrapper> DanhSachHoaDonFiltered { get; set; }

        private HoaDonWrapper _hoaDonDuocChon;
        public HoaDonWrapper HoaDonDuocChon
        {
            get => _hoaDonDuocChon;
            set { _hoaDonDuocChon = value; OnPropertyChanged(); }
        }

        private string _searchKeyword = "";
        public string SearchKeyword
        {
            get => _searchKeyword;
            set { _searchKeyword = value; OnPropertyChanged(); ThucHienLocHoaDon(); }
        }

        public ObservableCollection<SanPham> ChiTietSanPham { get; set; } = new ObservableCollection<SanPham>();
        public ObservableCollection<ThuCung> ChiTietThuCung { get; set; } = new ObservableCollection<ThuCung>();
        public ObservableCollection<DichVu> ChiTietDichVu { get; set; } = new ObservableCollection<DichVu>();

        public ICommand XemChiTietCommand { get; set; }
        public ICommand LamMoiCommand { get; set; }

        public Admin_HD_ViewModel()
        {
            _danhSachHoaDon = new ObservableCollection<HoaDonWrapper>();
            DanhSachHoaDonFiltered = new ObservableCollection<HoaDonWrapper>();

            XemChiTietCommand = new RelayCommand<object>((p) => MoPopupChiTietHoaDon(), (p) => HoaDonDuocChon != null);
            LamMoiCommand = new RelayCommand<object>((p) => LoadDanhSachHoaDonTuDB());

            LoadDanhSachHoaDonTuDB();
        }

        private void LoadDanhSachHoaDonTuDB()
        {
            try
            {
                _danhSachHoaDon.Clear();

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    // SQL của bạn thực tế ĐÃ JOIN sẵn kh.TenKH và nv.TenNV rồi! Rất tốt!
                    string query = @"SELECT hd.MaHD, hd.NgayLap, hd.MaKH, kh.TenKH, hd.MaNV, nv.TenNV, hd.MaKM, hd.TongTien 
                                 FROM HOADON hd
                                 LEFT JOIN KHACHHANG kh ON hd.MaKH = kh.MaKH
                                 LEFT JOIN NHANVIEN nv ON hd.MaNV = nv.MaNV";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Đổi sang khởi tạo đối tượng Wrapper
                                HoaDonWrapper hd = new HoaDonWrapper();

                                hd.MaHD = reader["MaHD"].ToString().Trim();
                                hd.NgayLap = Convert.ToDateTime(reader["NgayLap"]);
                                hd.MaKH = reader["MaKH"].ToString().Trim();
                                hd.MaNV = reader["MaNV"].ToString().Trim();
                                hd.MaKM = reader["MaKM"] != DBNull.Value ? reader["MaKM"].ToString().Trim() : "";
                                hd.TongTien = Convert.ToDecimal(reader["TongTien"]);

                                // ĐỌC THÊM TÊN TỪ DATABASE GÁN VÀO CÁC THUỘC TÍNH WRAPPER
                                hd.TenKH = reader["TenKH"] != DBNull.Value ? reader["TenKH"].ToString().Trim() : "Khách vãng lai";
                                hd.TenNV = reader["TenNV"] != DBNull.Value ? reader["TenNV"].ToString().Trim() : "N/A";

                                _danhSachHoaDon.Add(hd);
                            }
                        }
                    }
                }

                ThucHienLocHoaDon();
                if (DanhSachHoaDonFiltered.Count > 0) HoaDonDuocChon = DanhSachHoaDonFiltered[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn từ SQL Server:\n" + ex.Message, "Lỗi Kết Nối", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// TRUY VẤN CHI TIẾT (DYNAMIC POP-UP): Quét dữ liệu từ 3 bảng chi tiết dựa trên MaHD được chọn
        /// </summary>
        private void MoPopupChiTietHoaDon()
        {
            if (HoaDonDuocChon == null) return;

            try
            {
                // CHỈ LÀM ĐÚNG 2 DÒNG NÀY:
                // 1. Tạo View và truyền Mã hóa đơn vào hàm khởi tạo của nó
                Admin_ChiTietHD_View popup = new Admin_ChiTietHD_View(HoaDonDuocChon.MaHD);

                // 2. Hiển thị cửa sổ lên
                popup.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị cửa sổ chi tiết:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ThucHienLocHoaDon()
        {
            DanhSachHoaDonFiltered.Clear();
            var result = _danhSachHoaDon.Where(x =>
                x.MaHD.ToLower().Contains(SearchKeyword.ToLower()) ||
                x.TenKH.ToLower().Contains(SearchKeyword.ToLower()) ||
                x.TenNV.ToLower().Contains(SearchKeyword.ToLower())
            );

            foreach (var item in result) DanhSachHoaDonFiltered.Add(item);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public class HoaDonWrapper
    {
        // Giữ lại các thuộc tính cơ bản của Hóa Đơn
        public string MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public string MaKH { get; set; }
        public string MaNV { get; set; }
        public string MaKM { get; set; }
        public decimal TongTien { get; set; }

        // --- CÁC THUỘC TÍNH WRAPPER BỔ SUNG ĐỂ BINDING TÊN ---
        public string TenKH { get; set; }
        public string TenNV { get; set; }
    }
}