using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.ViewModels.NhanViens;
using QLCuaHangThuCung.Views.NhanVien;
using QLCuaHangThuCung.Views.Admin;

namespace QLCuaHangThuCung.ViewModels.Sercurity
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly Window _loginWindow;

        [ObservableProperty]
        private string _tenDangNhap = "";

        [ObservableProperty]
        private string _matKhau = "";

        [ObservableProperty]
        private string _thongBaoLoi = "";

        [ObservableProperty]
        private bool _coLoi;

        public LoginViewModel(Window loginWindow)
        {
            _loginWindow = loginWindow;
        }

        [RelayCommand]
        private async Task DangNhap()
        {
            if (string.IsNullOrWhiteSpace(TenDangNhap) || string.IsNullOrWhiteSpace(MatKhau))
            {
                ThongBaoLoi = "❌ Vui lòng nhập đầy đủ tài khoản và mật khẩu.";
                CoLoi = true;
                return;
            }

            XoaTrangThaiLoi();

            try
            {
                string query = @"
                    SELECT nv.MaNV, nv.TenNV, nv.MaCV, tk.TenDangNhap
                    FROM TAIKHOAN tk
                    INNER JOIN NHANVIEN nv ON tk.MaNV = nv.MaNV
                    WHERE BINARY_CHECKSUM(tk.TenDangNhap) = BINARY_CHECKSUM(@TenDN) 
                      AND BINARY_CHECKSUM(tk.MatKhau) = BINARY_CHECKSUM(@MK)";

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDN", TenDangNhap.Trim());
                        cmd.Parameters.AddWithValue("@MK", MatKhau.Trim());

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                string maNV = reader["MaNV"].ToString();
                                string tenNV = reader["TenNV"].ToString();
                                string chucVu = reader["MaCV"].ToString();
                                string username = reader["TenDangNhap"].ToString();

                                UserRole role = (chucVu.ToUpper() == "ADMIN" || chucVu.ToUpper() == "CV01")
                                    ? UserRole.Admin
                                    : UserRole.NhanVien;

                                RoleManager.LoggedInUser = new CurrentUser
                                {
                                    MaNV = maNV,
                                    TenNV = tenNV,
                                    TenDangNhap = username,
                                    Role = role
                                };

                                if (role == UserRole.Admin)
                                {
                                    AdminView mainAdmin = new AdminView();
                                    mainAdmin.Show();
                                }
                                else
                                {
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
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu khi đăng nhập:\n" + ex.Message,
                                "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void XoaTrangThaiLoi()
        {
            CoLoi = false;
            ThongBaoLoi = string.Empty;
        }
    }
}