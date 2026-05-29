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
using QLCuaHangThuCung.Models;

namespace QLCuaHangThuCung.ViewModels.NhanViens
{
    public class NhanVien_QLKhachHang_ViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<KhachHang> _danhSachKhachHang;
        private ObservableCollection<KhachHang> _allKhachHangBackup; // Bộ đệm hỗ trợ Live Search nhanh
        private ObservableCollection<ThuCung> _danhSachThuCungCuaKhach;
        private ObservableCollection<HoaDon> _lichSuGiaoDichKhachHang;
        private string _mauNenThongTinInput = "#FFFFFF";
        private string _hangKhachHangHienTai = "Mới";

        public string MauNenThongTinInput
        {
            get => _mauNenThongTinInput;
            set { _mauNenThongTinInput = value; OnPropertyChanged(); }
        }

        public string HangKhachHangHienTai
        {
            get => _hangKhachHangHienTai;
            set { _hangKhachHangHienTai = value; OnPropertyChanged(); }
        }
        public ObservableCollection<KhachHang> DanhSachKhachHang
        {
            get => _danhSachKhachHang;
            set { _danhSachKhachHang = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ThuCung> DanhSachThuCungCuaKhach
        {
            get => _danhSachThuCungCuaKhach;
            set { _danhSachThuCungCuaKhach = value; OnPropertyChanged(); }
        }

        public ObservableCollection<HoaDon> LichSuGiaoDichKhachHang
        {
            get => _lichSuGiaoDichKhachHang;
            set { _lichSuGiaoDichKhachHang = value; OnPropertyChanged(); }
        }

        private KhachHang _khachHangDuocChon;
        public KhachHang KhachHangDuocChon
        {
            get => _khachHangDuocChon;
            set
            {
                _khachHangDuocChon = value;
                OnPropertyChanged();
                if (_khachHangDuocChon != null)
                {
                    TenKHInput = _khachHangDuocChon.TenKH;
                    DienThoaiInput = _khachHangDuocChon.SDT;
                    DiaChiInput = _khachHangDuocChon.DC;
                    MauNenThongTinInput = _khachHangDuocChon.HexMauHang;
                    HangKhachHangHienTai = _khachHangDuocChon.HangKhachHang;

                    LoadThongTinPhu(_khachHangDuocChon.MaKH);
                }
            }
        }

        private string _tenKHInput;
        private string _dienThoaiInput;
        private string _diaChiInput;
        private string _keyWordTimKiem;

        public string TenKHInput { get => _tenKHInput; set { _tenKHInput = value; OnPropertyChanged(); } }
        public string DienThoaiInput { get => _dienThoaiInput; set { _dienThoaiInput = value; OnPropertyChanged(); } }
        public string DiaChiInput { get => _diaChiInput; set { _diaChiInput = value; OnPropertyChanged(); } }

        public string KeyWordTimKiem
        {
            get => _keyWordTimKiem;
            set
            {
                _keyWordTimKiem = value;
                OnPropertyChanged();
                ThucHienTimKiemKieuLive();
            }
        }

        // --- Commands ---
        public ICommand ThemKhachHangCommand { get; set; }
        public ICommand CapNhatKhachHangCommand { get; set; }
        public ICommand LamMoiFormCommand { get; set; }

        // --- Constructor ---
        public NhanVien_QLKhachHang_ViewModel()
        {
            DanhSachKhachHang = new ObservableCollection<KhachHang>();
            _allKhachHangBackup = new ObservableCollection<KhachHang>();
            DanhSachThuCungCuaKhach = new ObservableCollection<ThuCung>();
            LichSuGiaoDichKhachHang = new ObservableCollection<HoaDon>();

            ThemKhachHangCommand = new RelayCommand(p => ThucHienThemKhach());
            CapNhatKhachHangCommand = new RelayCommand(p => ThucHienCapNhatKhach(), p => KhachHangDuocChon != null);
            LamMoiFormCommand = new RelayCommand(p => ThucHienXoaTrangForm());

            LoadDanhSachKhachHang();
        }

        private void LoadDanhSachKhachHang()
        {
            try
            {
                _allKhachHangBackup.Clear();
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT MaKH, TenKH, SDT, DC FROM KHACHHANG";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var kh = new KhachHang
                        {
                            MaKH = reader["MaKH"].ToString(),
                            TenKH = reader["TenKH"].ToString(),
                            SDT = reader["SDT"].ToString(),
                            DC = reader["DC"].ToString()
                        };
                        _allKhachHangBackup.Add(kh);
                    }
                    reader.Close();

                    foreach (var khach in _allKhachHangBackup)
                    {
                        string funcQuery = "SELECT dbo.fn_DemSoHoaDonKhachHang(@MaKH)";
                        using (SqlCommand funcCmd = new SqlCommand(funcQuery, conn))
                        {
                            funcCmd.Parameters.AddWithValue("@MaKH", khach.MaKH);
                            object result = funcCmd.ExecuteScalar();
                            khach.SoHoaDonSQL = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                        }
                    }
                }

                DanhSachKhachHang = new ObservableCollection<KhachHang>(_allKhachHangBackup);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Thông báo lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ThucHienTimKiemKieuLive()
        {
            if (string.IsNullOrWhiteSpace(KeyWordTimKiem))
            {
                DanhSachKhachHang = new ObservableCollection<KhachHang>(_allKhachHangBackup);
            }
            else
            {
                var tuKhoa = KeyWordTimKiem.ToLower();
                var ketQuaLoc = _allKhachHangBackup.Where(k =>
                    (k.TenKH != null && k.TenKH.ToLower().Contains(tuKhoa)) ||
                    (k.SDT != null && k.SDT.Contains(tuKhoa))
                ).ToList();

                DanhSachKhachHang = new ObservableCollection<KhachHang>(ketQuaLoc);
            }
        }

        private void LoadThongTinPhu(string maKH)
        {
            DanhSachThuCungCuaKhach.Clear();
            LichSuGiaoDichKhachHang.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    string petQuery = @"
                SELECT tc.TenTC, l.TenLoai AS Giong, tc.Tuoi 
                FROM CT_HOADON_TC cttc
                INNER JOIN HOADON hd ON cttc.MaHD = hd.MaHD
                INNER JOIN THUCUNG tc ON cttc.MaTC = tc.MaTC
                INNER JOIN LOAITHUCUNG l ON tc.MaLoai = l.MaLoai
                WHERE hd.MaKH = @MaKH";

                    SqlCommand petCmd = new SqlCommand(petQuery, conn);
                    petCmd.Parameters.AddWithValue("@MaKH", maKH);
                    using (SqlDataReader r = petCmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachThuCungCuaKhach.Add(new ThuCung
                            {
                                TenTC = r["TenTC"].ToString(),
                                Giong = r["Giong"].ToString(),
                                Tuoi = Convert.ToInt32(r["Tuoi"])
                            });
                        }
                    }

                    string hdQuery = "SELECT MaHD, NgayLap, TongTien FROM HOADON WHERE MaKH = @MaKH ORDER BY NgayLap DESC";
                    SqlCommand hdCmd = new SqlCommand(hdQuery, conn);
                    hdCmd.Parameters.AddWithValue("@MaKH", maKH);
                    using (SqlDataReader r = hdCmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            LichSuGiaoDichKhachHang.Add(new HoaDon
                            {
                                MaHD = r["MaHD"].ToString(),
                                NgayLap = Convert.ToDateTime(r["NgayLap"]),
                                TongTien = Convert.ToDecimal(r["TongTien"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi tải thông tin chi tiết phụ: " + ex.Message);
            }
        }

        private void ThucHienThemKhach()
        {
            if (string.IsNullOrWhiteSpace(TenKHInput) || string.IsNullOrWhiteSpace(DienThoaiInput))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ Tên và Số Điện Thoại khách hàng!", "Nhắc nhở");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string maNew = "";
                    string maxCodeQuery = "SELECT TOP 1 MaKH FROM KHACHHANG WHERE MaKH LIKE 'KH%' ORDER BY MaKH DESC";

                    using (SqlCommand maxCmd = new SqlCommand(maxCodeQuery, conn))
                    {
                        object result = maxCmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string maxCode = result.ToString();
                            string soDuoiStr = maxCode.Substring(2);

                            if (int.TryParse(soDuoiStr, out int soDuoiHienTai))
                            {
                                int soDuoiMoi = soDuoiHienTai + 1;
                                maNew = "KH" + soDuoiMoi.ToString("D2");
                            }
                        }
                    }

                    string insertQuery = "INSERT INTO KHACHHANG (MaKH, TenKH, SDT, DC) VALUES (@MaKH, @TenKH, @SDT, @DC)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@MaKH", maNew);
                        insertCmd.Parameters.AddWithValue("@TenKH", TenKHInput);
                        insertCmd.Parameters.AddWithValue("@SDT", DienThoaiInput);
                        insertCmd.Parameters.AddWithValue("@DC", string.IsNullOrEmpty(DiaChiInput) ? (object)DBNull.Value : DiaChiInput);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Thêm khách hàng thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadDanhSachKhachHang();
                    ThucHienXoaTrangForm();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thêm khách hàng: " + ex.Message); }
        }

        private void ThucHienCapNhatKhach()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE KHACHHANG SET TenKH = @TenKH, SDT = @SDT, DC = @DC WHERE MaKH = @MaKH";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@MaKH", KhachHangDuocChon.MaKH);
                    cmd.Parameters.AddWithValue("@TenKH", TenKHInput);
                    cmd.Parameters.AddWithValue("@SDT", DienThoaiInput);
                    cmd.Parameters.AddWithValue("@DC", string.IsNullOrEmpty(DiaChiInput) ? (object)DBNull.Value : DiaChiInput);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadDanhSachKhachHang();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi cập nhật khách hàng: " + ex.Message); }
        }

        private void ThucHienXoaTrangForm()
        {
            TenKHInput = "";
            DienThoaiInput = "";
            DiaChiInput = "";
            MauNenThongTinInput = "#FFFFFF";
            HangKhachHangHienTai = "Mới";
            KhachHangDuocChon = null;
            DanhSachThuCungCuaKhach.Clear();
            LichSuGiaoDichKhachHang.Clear();
        }

        // --- Property Changed ---
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // --- Lớp RelayCommand dùng chung để xử lý Command Binding ---
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null) { _execute = execute; _canExecute = canExecute; }
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged { add => CommandManager.RequerySuggested += value; remove => CommandManager.RequerySuggested -= value; }
    }
}