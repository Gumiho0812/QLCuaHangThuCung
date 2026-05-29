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

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public class Admin_NS_ViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<NhanVien> _danhSachNhanVien;
        public ObservableCollection<NhanVien> DanhSachNhanVienFiltered { get; set; }

        private ObservableCollection<ChucVuHienThi> _danhSachChucVu;
        public ObservableCollection<ChucVuHienThi> DanhSachChucVu
        {
            get => _danhSachChucVu;
            set { _danhSachChucVu = value; OnPropertyChanged(); }
        }

        private ObservableCollection<CuaHangHienThi> _danhSachCuaHang;
        public ObservableCollection<CuaHangHienThi> DanhSachCuaHang
        {
            get => _danhSachCuaHang;
            set { _danhSachCuaHang = value; OnPropertyChanged(); }
        }

        private NhanVien _nhanVienDuocChon;
        public NhanVien NhanVienDuocChon
        {
            get => _nhanVienDuocChon;
            set { _nhanVienDuocChon = value; OnPropertyChanged(); }
        }

        private string _searchKeyword = "";
        public string SearchKeyword
        {
            get => _searchKeyword;
            set { _searchKeyword = value; OnPropertyChanged(); ThucHienLocDuLieu(); }
        }

        public ICommand ThemNhanVienCommand { get; set; }
        public ICommand LuuThayDoiCommand { get; set; }
        public ICommand ThemChucVuCommand { get; set; }

        public Admin_NS_ViewModel()
        {
            _danhSachNhanVien = new ObservableCollection<NhanVien>();
            DanhSachNhanVienFiltered = new ObservableCollection<NhanVien>();

            ThemNhanVienCommand = new RelayCommand<object>((p) => KichHoatThemMoi());
            LuuThayDoiCommand = new RelayCommand<object>((p) => ThucHienGhiXuongDB());
            ThemChucVuCommand = new RelayCommand<object>((p) => ThucHienThemChucVuMoi());
            LoadDanhSachChucVuHienThi();
            LoadDanhSachCuaHangHienThi();

            LoadDanhSachNhanVienTuDB();
        }

        /// <summary>
        /// ĐỌC REALTIME: Đã bổ sung SELECT đầy đủ các cột MaCH, GioiTinh, DC để tránh mất mát dữ liệu
        /// </summary>
        private void LoadDanhSachNhanVienTuDB()
        {
            try
            {
                _danhSachNhanVien.Clear();

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT MaNV, MaCH, TenNV, GioiTinh, MaCV, SDT, DC FROM NHANVIEN";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _danhSachNhanVien.Add(new NhanVien
                                {
                                    MaNV = reader["MaNV"].ToString().Trim(),
                                    MaCH = reader["MaCH"] != DBNull.Value ? reader["MaCH"].ToString().Trim() : "",
                                    TenNV = reader["TenNV"].ToString(),
                                    GioiTinh = reader["GioiTinh"] != DBNull.Value ? reader["GioiTinh"].ToString().Trim() : "Nam",
                                    MaCV = reader["MaCV"] != DBNull.Value ? reader["MaCV"].ToString().Trim() : "",
                                    SDT = reader["SDT"] != DBNull.Value ? reader["SDT"].ToString().Trim() : "",
                                    DC = reader["DC"] != DBNull.Value ? reader["DC"].ToString() : ""
                                });
                            }
                        }
                    }
                }

                ThucHienLocDuLieu();
                if (DanhSachNhanVienFiltered.Count > 0) NhanVienDuocChon = DanhSachNhanVienFiltered[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không thể nạp danh sách nhân sự từ SQL:\n" + ex.Message, "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// GHI DỮ LIỆU ĐỘNG: Thêm đầy đủ Parameter tránh lỗi lọt lưới NULL xuống DB
        /// </summary>
        private void ThucHienGhiXuongDB()
        {
            if (NhanVienDuocChon == null) return;

            if (string.IsNullOrWhiteSpace(NhanVienDuocChon.TenNV))
            {
                MessageBox.Show("Họ tên nhân viên không được để trống!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NhanVienDuocChon.MaCV == "CV01" && NhanVienDuocChon.MaNV != "NV01")
            {
                MessageBox.Show("Mã chức vụ CV01 (Admin) là duy nhất, không thể gán cho nhân viên khác!",
                                "Cảnh báo bảo mật",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM NHANVIEN WHERE MaNV = @MaNV";
                    bool isExist = false;
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaNV", NhanVienDuocChon.MaNV);
                        isExist = (int)checkCmd.ExecuteScalar() > 0;
                    }

                    string actionQuery = isExist
                        ? "UPDATE NHANVIEN SET MaCH = @MaCH, TenNV = @TenNV, GioiTinh = @GioiTinh, MaCV = @MaCV, SDT = @SDT, DC = @DC WHERE MaNV = @MaNV"
                        : "INSERT INTO NHANVIEN (MaNV, MaCH, TenNV, GioiTinh, MaCV, SDT, DC) VALUES (@MaNV, @MaCH, @TenNV, @GioiTinh, @MaCV, @SDT, @DC)";

                    using (SqlCommand cmd = new SqlCommand(actionQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", NhanVienDuocChon.MaNV);
                        cmd.Parameters.AddWithValue("@MaCH", string.IsNullOrEmpty(NhanVienDuocChon.MaCH) ? "CH01" : NhanVienDuocChon.MaCH);
                        cmd.Parameters.AddWithValue("@TenNV", NhanVienDuocChon.TenNV);
                        cmd.Parameters.AddWithValue("@GioiTinh", string.IsNullOrEmpty(NhanVienDuocChon.GioiTinh) ? "Nam" : NhanVienDuocChon.GioiTinh);
                        cmd.Parameters.AddWithValue("@MaCV", string.IsNullOrEmpty(NhanVienDuocChon.MaCV) ? "CV02" : NhanVienDuocChon.MaCV);
                        cmd.Parameters.AddWithValue("@SDT", NhanVienDuocChon.SDT ?? "");
                        cmd.Parameters.AddWithValue("@DC", NhanVienDuocChon.DC ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Đồng bộ hồ sơ nhân viên [{NhanVienDuocChon.MaNV}] thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadDanhSachNhanVienTuDB();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Lỗi Database Constraint (SQL Error {sqlEx.Number}):\n" + sqlEx.Message, "Lỗi Ràng Buộc DB", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ThucHienLocDuLieu()
        {
            DanhSachNhanVienFiltered.Clear();
            var result = _danhSachNhanVien.Where(x =>
                x.TenNV.ToLower().Contains(SearchKeyword.ToLower()) ||
                x.MaNV.ToLower().Contains(SearchKeyword.ToLower()) ||
                (!string.IsNullOrEmpty(x.SDT) && x.SDT.Contains(SearchKeyword))
            );

            foreach (var item in result) DanhSachNhanVienFiltered.Add(item);
        }

        private void ThucHienThemChucVuMoi()
        {
            string tenCVMoi = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập tên Chức vụ / Vai trò mới cần thêm:",
                "Thêm Chức Vụ Mới",
                "");

            if (string.IsNullOrWhiteSpace(tenCVMoi)) return;

            string connectionString = "Data Source=HELLOBABY\\SQLLEARNING;Initial Catalog=QL_CuaHangThuCung;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string queryGetMax = "SELECT TOP 1 MaCV FROM CHUCVU ORDER BY MaCV DESC";
                    string newMaCV = "CV02";

                    using (SqlCommand cmdMax = new SqlCommand(queryGetMax, conn))
                    {
                        object result = cmdMax.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string maxMaCV = result.ToString().Trim();
                            if (maxMaCV.StartsWith("CV"))
                            {
                                if (int.TryParse(maxMaCV.Substring(2), out int currentNumber))
                                {
                                    int nextNumber = currentNumber + 1;
                                    newMaCV = nextNumber < 10 ? $"CV0{nextNumber}" : $"CV{nextNumber}";
                                }
                            }
                        }
                    }
                    string vaiTro= "NhanVien";
                    string queryInsert = "INSERT INTO CHUCVU (MaCV, TenCV, VaiTro) VALUES (@MaCV, @TenCV, @VaiTro)";
                    using (SqlCommand cmdInsert = new SqlCommand(queryInsert, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@MaCV", newMaCV);
                        cmdInsert.Parameters.AddWithValue("@TenCV", tenCVMoi.Trim());
                        cmdInsert.Parameters.AddWithValue("@VaiTro", vaiTro);
                        cmdInsert.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Đã thêm Chức vụ mới thành công:\n[{newMaCV}] - {tenCVMoi}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadDanhSachChucVuHienThi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm Chức vụ mới vào Cơ sở dữ liệu:\n" + ex.Message, "Lỗi thực thi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void KichHoatThemMoi()
        {
            int nextId = _danhSachNhanVien.Count + 1;
            string newMaNV = nextId < 10 ? $"NV0{nextId}" : $"NV{nextId}";

            var newEmp = new NhanVien
            {
                MaNV = newMaNV,
                TenNV = "Nhân Viên Mới",
                MaCH = "CH01",
                GioiTinh = "Nam",
                MaCV = "CV02",
                SDT = "",
                DC = ""
            };

            _danhSachNhanVien.Add(newEmp);
            ThucHienLocDuLieu();
            NhanVienDuocChon = newEmp;
        }

        private void LoadDanhSachChucVuHienThi()
        {
            DanhSachChucVu = new ObservableCollection<ChucVuHienThi>();
            string connectionString = "Data Source=HELLOBABY\\SQLLEARNING;Initial Catalog=QL_CuaHangThuCung;Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT MaCV, TenCV FROM CHUCVU WHERE MaCV != 'CV01'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachChucVu.Add(new ChucVuHienThi
                            {
                                MaCV = r["MaCV"].ToString().Trim(),
                                TenCV = r["TenCV"].ToString().Trim()
                            });
                        }
                    }
                }
            }
        }

        private void LoadDanhSachCuaHangHienThi()
        {
            DanhSachCuaHang = new ObservableCollection<CuaHangHienThi>();
            string connectionString = "Data Source=HELLOBABY\\SQLLEARNING;Initial Catalog=QL_CuaHangThuCung;Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT MaCH, TenCH FROM CUAHANG";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachCuaHang.Add(new CuaHangHienThi
                            {
                                MaCH = r["MaCH"].ToString().Trim(),
                                TenCH = r["TenCH"].ToString().Trim()
                            });
                        }
                    }
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // 2 Lớp Wrapper hỗ trợ hiển thị đẹp "Mã - Tên" trên ComboBox động
    public class ChucVuHienThi
    {
        public string MaCV { get; set; }
        public string TenCV { get; set; }
        public string MaCV_TenCV => $"{MaCV} - {TenCV}";
    }

    public class CuaHangHienThi
    {
        public string MaCH { get; set; }
        public string TenCH { get; set; }
        public string MaCH_TenCH => $"{MaCH} - {TenCH}";
    }
}