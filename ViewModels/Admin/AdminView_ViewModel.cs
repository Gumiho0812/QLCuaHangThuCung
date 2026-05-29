using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.Views.Admin;
using QLCuaHangThuCung.Views.Sercurity;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public partial class AdminView_ViewModel : ObservableObject, INotifyPropertyChanged
    {
        private string _manHinhHienTai = "TongQuan";
        public string ManHinhHienTai
        {
            get => _manHinhHienTai;
            set { _manHinhHienTai = value; OnPropertyChanged(); }
        }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        private string _tenManHinhHienTai = "Tổng Quan Hệ Thống";
        public string TenManHinhHienTai
        {
            get => _tenManHinhHienTai;
            set { _tenManHinhHienTai = value; OnPropertyChanged(); }
        }

        private string _moTaManHinhHienTai = "Chào mừng bạn trở lại, hệ thống vận hành ổn định.";
        public string MoTaManHinhHienTai
        {
            get => _moTaManHinhHienTai;
            set { _moTaManHinhHienTai = value; OnPropertyChanged(); }
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TenAdmin))]
        [NotifyPropertyChangedFor(nameof(MaCV))]
        private NhanVien _adminHienTai;

        public string TenAdmin => AdminHienTai?.TenNV ?? "Đỗ Thị Hoa";
        public string MaCV => AdminHienTai?.MaCV ?? "Quản lý";
        private string _thoiGianHeThong;
        public string ThoiGianHeThong
        {
            get => _thoiGianHeThong;
            set { _thoiGianHeThong = value; OnPropertyChanged(); }
        }

        public ICommand ThayDoiManHinhCommand { get; set; }
        public ICommand XemHoSoCommand { get; set; }
        public ICommand DangXuatCommand { get; set; }

        // --- CONSTRUCTOR ---
        public AdminView_ViewModel()
        {
            CurrentView = new Admin_TQ_View();


            ThayDoiManHinhCommand = new RelayCommand<string>(ThucHienChuyenManHinh);

            XemHoSoCommand = new RelayCommand<object>((p) => MessageBox.Show("Chức năng xem thông tin cá nhân hiện đang được cập nhật!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information));

            DangXuatCommand = new RelayCommand<object>(ThucHienDangXuat);

            ThoiGianHeThong = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) => ThoiGianHeThong = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
            timer.Start();
        }

        public void ThucHienChuyenManHinh(string targetMenu)
        {
            if (string.IsNullOrEmpty(targetMenu)) return;

            ManHinhHienTai = targetMenu;

            switch (targetMenu)
            {
                case "TongQuan":
                    CurrentView = new Admin_TQ_View();
                    TenManHinhHienTai = "Tổng Quan Hệ Thống";
                    MoTaManHinhHienTai = "Dữ liệu thống kê thời gian thực từ Database.";
                    break;

                case "QuanLySanPham":
                    CurrentView = new Admin_CTSP_View();
                    TenManHinhHienTai = "Quản Lý Sản Phẩm / Hàng Hóa";
                    MoTaManHinhHienTai = "Xem, cập nhật danh mục sản phẩm và quản lý thông tin thú cưng.";
                    break;

                case "NhanSu":
                    CurrentView = new Admin_NS_View();
                    TenManHinhHienTai = "Quản Lý Nhân Sự";
                    MoTaManHinhHienTai = "Quản lý thông tin nhân viên và quyền hạn.";
                    break;

                case "KhachHang":
                    CurrentView = new Admin_KH_View();
                    TenManHinhHienTai = "Quản Lý Khách Hàng";
                    MoTaManHinhHienTai = "Thông tin thành viên và lịch sử tích điểm thẻ thành viên.";
                    break;

                case "ThanhToan":
                    CurrentView = new Admin_HD_View();
                    TenManHinhHienTai = "Hóa Đơn & Thanh Toán";
                    MoTaManHinhHienTai = "Lập hóa đơn bán thú cưng, dịch vụ chăm sóc và áp dụng mã giảm giá.";
                    break;
            }
        }

        private void ThucHienDangXuat(object parameter)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống Petime không?",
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
                        if (window is AdminView)
                        {
                            window.Close();
                            break;
                        }
                    }
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Predicate<T> _canExecute;

        public RelayCommand(Action<T> execute, Predicate<T> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute((T)parameter);
        public void Execute(object parameter) => _execute((T)parameter);
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}