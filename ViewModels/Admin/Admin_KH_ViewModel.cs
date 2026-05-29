using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public class KhachHangModel : INotifyPropertyChanged
    {
        private string _maKH;
        private string _tenKH;
        private string _sdt;
        private string _dc;

        public string MaKH { get => _maKH; set { _maKH = value; OnPropertyChanged(); } }
        public string TenKH { get => _tenKH; set { _tenKH = value; OnPropertyChanged(); } }
        public string SDT { get => _sdt; set { _sdt = value; OnPropertyChanged(); } }
        public string DC { get => _dc; set { _dc = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class Admin_KH_ViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<KhachHangModel> _danhSachKhachHang;

        public ObservableCollection<KhachHangModel> DanhSachKhachHangFiltered { get; set; }

        private KhachHangModel _khachHangDuocChon;
        public KhachHangModel KhachHangDuocChon
        {
            get => _khachHangDuocChon;
            set
            {
                _khachHangDuocChon = value;
                OnPropertyChanged();
                CapNhatThongKeSQL_Realtime();
            }
        }

        private string _searchKeyword = "";
        public string SearchKeyword
        {
            get => _searchKeyword;
            set
            {
                _searchKeyword = value;
                OnPropertyChanged();
                ThucHienLocDuLieu();
            }
        }

        private int _soHoaDonSQL;
        public int SoHoaDonSQL
        {
            get => _soHoaDonSQL;
            set { _soHoaDonSQL = value; OnPropertyChanged(); }
        }

        private string _hangThanhVien = "Khách Vãng Lai";
        public string HangThanhVien
        {
            get => _hangThanhVien;
            set { _hangThanhVien = value; OnPropertyChanged(); }
        }

        public ICommand ThemKhachHangCommand { get; set; }
        public ICommand LuuThayDoiCommand { get; set; }

        // --- CONSTRUCTOR ---
        public Admin_KH_ViewModel()
        {
            _danhSachKhachHang = new ObservableCollection<KhachHangModel>();
            DanhSachKhachHangFiltered = new ObservableCollection<KhachHangModel>();

            ThemKhachHangCommand = new RelayCommand<object>((p) => KichHoatThemMoiKhachHang());
            LuuThayDoiCommand = new RelayCommand<object>((p) => ThucHienGhiDuLieuXuongDB());

            LoadDanhSachKhachHangTuDB();
        }

        /// <summary>
        /// 1. LẤY DỮ LIỆU GỐC: SELECT * FROM KHACHHANG
        /// </summary>
        private void LoadDanhSachKhachHangTuDB()
        {
            try
            {
                _danhSachKhachHang.Clear();

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT MaKH, TenKH, SDT, DC FROM KHACHHANG";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _danhSachKhachHang.Add(new KhachHangModel
                                {
                                    MaKH = reader["MaKH"].ToString().Trim(),
                                    TenKH = reader["TenKH"].ToString(),
                                    SDT = reader["SDT"].ToString().Trim(),
                                    DC = reader["DC"].ToString()
                                });
                            }
                        }
                    }
                }

                ThucHienLocDuLieu();

                // Chọn mặc định dòng đầu tiên trong bảng nếu có dữ liệu
                if (DanhSachKhachHangFiltered.Count > 0)
                {
                    KhachHangDuocChon = DanhSachKhachHangFiltered[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không thể tải danh sách Khách hàng từ SQL Server:\n" + ex.Message,
                                "Lỗi Kết Nối", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 2. ĐỌC DỮ LIỆU LIVE QUA FUNCTION: Gọi trực tiếp hàm dbo.fn_DemSoHoaDonKhachHang(@MaKH)
        /// </summary>
        private void CapNhatThongKeSQL_Realtime()
        {
            if (KhachHangDuocChon == null || string.IsNullOrEmpty(KhachHangDuocChon.MaKH))
            {
                SoHoaDonSQL = 0;
                HangThanhVien = "Chưa có thông tin";
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    // Thực thi chạy hàm Scalar Function trong DB của ông để đếm số hóa đơn thời gian thực
                    string query = "SELECT dbo.fn_DemSoHoaDonKhachHang(@MaKH)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", KhachHangDuocChon.MaKH);

                        object result = cmd.ExecuteScalar();
                        SoHoaDonSQL = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }

                // Tính toán xếp hạng dựa trên kết quả thật lấy từ hàm SQL lên
                if (SoHoaDonSQL >= 2) HangThanhVien = "🌟 Hạng Vàng (VIP)";
                else if (SoHoaDonSQL == 1) HangThanhVien = "☘️ Thành Viên Bạc";
                else HangThanhVien = "👤 Khách Mới / Vãng Lai";
            }
            catch (Exception ex)
            {
                // Nếu lỗi kết nối hay sai tên hàm, app sẽ báo ngay thay vì chạy ngầm
                System.Diagnostics.Debug.WriteLine("Lỗi chạy Scalar Function: " + ex.Message);
                SoHoaDonSQL = 0;
                HangThanhVien = "Lỗi SQL Function";
            }
        }

        /// <summary>
        /// 3. GHI DỮ LIỆU ĐỘNG: Thực thi câu lệnh UPDATE hoặc INSERT trực tiếp xuống Database
        /// </summary>
        private void ThucHienGhiDuLieuXuongDB()
        {
            if (KhachHangDuocChon == null) return;

            if (string.IsNullOrWhiteSpace(KhachHangDuocChon.TenKH) || string.IsNullOrWhiteSpace(KhachHangDuocChon.SDT))
            {
                MessageBox.Show("Họ tên và Số điện thoại không được để trống!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM KHACHHANG WHERE MaKH = @MaKH";
                    bool isExist = false;
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaKH", KhachHangDuocChon.MaKH);
                        isExist = (int)checkCmd.ExecuteScalar() > 0;
                    }

                    string actionQuery = "";
                    if (isExist)
                    {
                        actionQuery = "UPDATE KHACHHANG SET TenKH = @TenKH, SDT = @SDT, DC = @DC WHERE MaKH = @MaKH";
                    }
                    else
                    {
                        actionQuery = "INSERT INTO KHACHHANG (MaKH, TenKH, SDT, DC) VALUES (@MaKH, @TenKH, @SDT, @DC)";
                    }

                    using (SqlCommand cmd = new SqlCommand(actionQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", KhachHangDuocChon.MaKH);
                        cmd.Parameters.AddWithValue("@TenKH", KhachHangDuocChon.TenKH);
                        cmd.Parameters.AddWithValue("@SDT", KhachHangDuocChon.SDT);
                        cmd.Parameters.AddWithValue("@DC", KhachHangDuocChon.DC ?? (object)DBNull.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Đã lưu đồng bộ thông tin khách hàng [{KhachHangDuocChon.MaKH}] xuống SQL Server thành công!",
                                "Thành Công", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadDanhSachKhachHangTuDB();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Lỗi Cơ Sở Dữ Liệu SQL Server:\nSố lỗi: {sqlEx.Number}\nChi tiết: {sqlEx.Message}",
                                "Lỗi Database Constraint", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống khi lưu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ThucHienLocDuLieu()
        {
            DanhSachKhachHangFiltered.Clear();
            var result = _danhSachKhachHang.Where(x =>
                x.TenKH.ToLower().Contains(SearchKeyword.ToLower()) ||
                x.SDT.Contains(SearchKeyword) ||
                x.MaKH.ToLower().Contains(SearchKeyword.ToLower())
            );

            foreach (var item in result)
            {
                DanhSachKhachHangFiltered.Add(item);
            }
        }

        private void KichHoatThemMoiKhachHang()
        {
            int nextId = _danhSachKhachHang.Count + 1;
            string newMaKH = nextId < 10 ? $"KH0{nextId}" : $"KH{nextId}";

            var newCust = new KhachHangModel
            {
                MaKH = newMaKH,
                TenKH = "Nhập Tên Khách Hàng",
                SDT = "0900000000",
                DC = "Nhập Địa Chỉ"
            };

            _danhSachKhachHang.Add(newCust);
            ThucHienLocDuLieu();
            KhachHangDuocChon = newCust;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}