using System;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.Views.Sercurity;
using QLCuaHangThuCung.Views.NhanVien;

namespace QLCuaHangThuCung.ViewModels.NhanViens
{
    public partial class NhanVienView_ViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TenNhanVien))]
        [NotifyPropertyChangedFor(nameof(TenCV))]
        private NhanVien _nhanVienHienTai;

        public string TenNhanVien => NhanVienHienTai?.TenNV ?? "Đang tải...";
        public string TenCV => NhanVienHienTai?.MaCV ?? "Nhân viên";

        [ObservableProperty]
        private object _currentView;

        [ObservableProperty]
        private string _manHinhHienTai = "BanHang";

        public NhanVienView_ViewModel()
        {
            CurrentView = new NhanVien_BanHang_View();
        }


        /// <summary>
        /// Command xử lý chuyển đổi giữa các tab chức năng của nhân viên
        /// </summary>
        [RelayCommand]
        private void SwitchView(string targetMenu)
        {
            if (string.IsNullOrEmpty(targetMenu)) return;

            CurrentView = targetMenu;

            switch (targetMenu)
            {
                case "BanHang":
                    CurrentView = new NhanVien_BanHang_View(); // Thay bằng View bán hàng của ông
                    break;

                case "KhachHang":
                    CurrentView = new NhanVien_QLKhachHang_View(); // Thay bằng View khách hàng của ông
                    break;

                case "TraCuu":
                    // CurrentView = new NhanVien_TraCuu_View(); // Thay bằng View tra cứu của ông
                    break;
            }
        }

        /// <summary>
        /// Command xử lý đăng xuất an toàn
        /// </summary>
        [RelayCommand]
        private void DangXuat(object parameter)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                                                      "Xác nhận đăng xuất",
                                                      MessageBoxButton.YesNo,
                                                      MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Login_View loginWin = new Login_View();
                loginWin.Show();

                if (parameter is Window currentWindow)
                {
                    currentWindow.Close();
                }
                else
                {
                    foreach (Window window in Application.Current.Windows)
                    {
                        if (window.DataContext == this)
                        {
                            window.Close();
                            break;
                        }
                    }
                }
            }
        }
    }
}