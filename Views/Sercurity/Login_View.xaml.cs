using System.Windows;
using QLCuaHangThuCung.ViewModels.Sercurity;

namespace QLCuaHangThuCung.Views.Sercurity
{
    /// <summary>
    /// Interaction logic for Login_View.xaml
    /// </summary>
    public partial class Login_View : Window
    {
        public Login_View()
        {
            InitializeComponent();
            // Gán DataContext trực tiếp cho màn hình Login
            this.DataContext = new LoginViewModel(this);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void TxtPassword_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (this.DataContext is LoginViewModel vm)
            {
                vm.MatKhau = ((System.Windows.Controls.PasswordBox)sender).Password;
            }
        }
    }
}
