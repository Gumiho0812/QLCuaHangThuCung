using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.ViewModels.Admin;
using QLCuaHangThuCung.ViewModels.NhanViens;
using QLCuaHangThuCung.Views.NhanVien;
using QLCuaHangThuCung.Views.Admin;

namespace QLCuaHangThuCung.ViewModels.Sercurity
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly Window _loginWindow; // Giữ tham chiếu để đóng màn hình login khi thành công

        private string _tenDangNhap;
        public string TenDangNhap
        {
            get => _tenDangNhap;
            set { _tenDangNhap = value; OnPropertyChanged(); XoaTrangThaiLoi(); }
        }

        private string _matKhau;
        public string MatKhau
        {
            get => _matKhau;
            set { _matKhau = value; OnPropertyChanged(); XoaTrangThaiLoi(); }
        }

        private string _thongBaoLoi;
        public string ThongBaoLoi
        {
            get => _thongBaoLoi;
            set { _thongBaoLoi = value; OnPropertyChanged(); }
        }

        private bool _coLoi;
        public bool CoLoi
        {
            get => _coLoi;
            set { _coLoi = value; OnPropertyChanged(); }
        }
        private NhanVien _nhanVienHienTai;
        public NhanVien NhanVienHienTai
        {
            get => _nhanVienHienTai;
            set { _nhanVienHienTai = value; OnPropertyChanged(); }
        }
        public ICommand DangNhapCommand { get; set; }

        public LoginViewModel(Window loginWindow)
        {
            _loginWindow = loginWindow;
            DangNhapCommand = new RelayCommand<object>(ThucHienDangNhap);
        }

        private void ThucHienDangNhap(object parameter)
        {
            if (string.IsNullOrWhiteSpace(TenDangNhap))
            {
                ThongBaoLoi = "⚠️ Tên đăng nhập không được để trống!";
                CoLoi = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(MatKhau))
            {
                ThongBaoLoi = "⚠️ Mật khẩu không được để trống!";
                CoLoi = true;
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // SỬA SQL: Dùng LEFT JOIN để tránh lỗi dữ liệu mẫu thiếu MaCV ở bảng NHANVIEN
                    string query = @"
                SELECT tk.TenDangNhap, nv.MaNV, nv.TenNV, 
                       ISNULL(cv.TenCV, N'Nhân viên') AS TenCV, 
                       ISNULL(cv.VaiTro, 'NhanVien') AS VaiTro
                FROM TAIKHOAN tk
                INNER JOIN NHANVIEN nv ON tk.MaNV = nv.MaNV
                LEFT JOIN CHUCVU cv ON nv.MaCV = cv.MaCV
                WHERE RTRIM(tk.TenDangNhap) = @User AND tk.MatKhau = @Pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", TenDangNhap.Trim());
                        cmd.Parameters.AddWithValue("@Pass", MatKhau);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string maNV = reader["MaNV"].ToString();
                                string tenNV = reader["TenNV"].ToString();
                                string chucVu = reader["TenCV"].ToString();
                                string vaiTro = reader["VaiTro"].ToString();

                                // THÀNH CÔNG: Phân luồng giao diện dựa vào vai trò
                                if (vaiTro == "Admin")
                                {
                                    MessageBox.Show($"Chào mừng Quản lý {tenNV} đăng nhập thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                                    AdminView mainAdmin = new AdminView();
                                    if (mainAdmin.DataContext is AdminView_ViewModel adminVM)
                                    {
                                        adminVM.AdminHienTai = new NhanVien { MaNV = maNV, TenNV = tenNV, MaCV = chucVu };
                                    }
                                    mainAdmin.Show();
                                }
                                else
                                {
                                    MessageBox.Show($"Chào mừng Nhân viên {tenNV} đăng nhập thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                                    NhanVienView_View mainNhanVien = new NhanVienView_View();
                                    if (mainNhanVien.DataContext is NhanVienView_ViewModel nvVM)
                                    {
                                        nvVM.NhanVienHienTai = new NhanVien { MaNV = maNV, TenNV = tenNV, MaCV = chucVu };
                                    }

                                    mainNhanVien.Show();
                                }

                                _loginWindow.Close();
                            }
                            else
                            {
                                ThongBaoLoi = "❌ Tên đăng nhập hoặc mật khẩu không chính xác.";
                                CoLoi = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu Login: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void XoaTrangThaiLoi()
        {
            CoLoi = false;
            ThongBaoLoi = string.Empty;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}