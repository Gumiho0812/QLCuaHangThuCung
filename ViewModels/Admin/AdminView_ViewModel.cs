using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.Views.Admin;
using QLCuaHangThuCung.Views.Sercurity;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public class AdminView_ViewModel : INotifyPropertyChanged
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

        private NhanVien _adminHienTai;
        public NhanVien AdminHienTai
        {
            get => _adminHienTai;
            set { _adminHienTai = value; OnPropertyChanged(); }
        }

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

            // Dữ liệu mặc định ban đầu, sẽ được ghi đè bằng user thật khi đăng nhập từ Login_View thành công
            AdminHienTai = new NhanVien
            {
                MaNV = "NV000",
                TenNV = "Lỗi",
                MaCV = "Super Admin"
            };

            ThayDoiManHinhCommand = new RelayCommand<string>(ThucHienChuyenManHinh);

            XemHoSoCommand = new RelayCommand<object>((p) => MessageBox.Show("Chức năng xem thông tin cá nhân hiện đang được cập nhật!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information));

            // Cập nhật logic xử lý Đăng xuất động thực tế
            DangXuatCommand = new RelayCommand<object>(ThucHienDangXuat);

            ThoiGianHeThong = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) => ThoiGianHeThong = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
            timer.Start();
        }

        /// <summary>
        /// Logic xử lý chuyển đổi giao diện động, cập nhật text tiêu đề dựa trên Parameter truyền từ Button
        /// </summary>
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

        /// <summary>
        /// Logic xử lý Đăng xuất: Hỏi xác nhận -> Đóng màn hình Admin hiện tại -> Mở lại Login
        /// </summary>
        private void ThucHienDangXuat(object parameter)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống Petime không?",
                                                      "Xác nhận đăng xuất",
                                                      MessageBoxButton.YesNo,
                                                      MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // Mở lại màn hình Đăng nhập (Login)
                Login_View loginWin = new Login_View();
                loginWin.Show();

                // Lấy tham chiếu Window hiện hành truyền từ XAML để đóng nó lại
                if (parameter is Window currentWindow)
                {
                    currentWindow.Close();
                }
                else
                {
                    // Trường hợp Fallback nếu không truyền Parameter từ XAML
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

    /// <summary>
    /// Class bổ trợ tạo Command nhanh chóng
    /// </summary>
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