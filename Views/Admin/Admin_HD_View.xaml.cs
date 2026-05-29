using System.Windows.Controls;
using System.Windows.Input;
using QLCuaHangThuCung.ViewModels.Admin;

namespace QLCuaHangThuCung.Views.Admin
{
    public partial class Admin_HD_View : UserControl
    {
        public Admin_HD_View()
        {
            InitializeComponent();
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is Admin_HD_ViewModel vm)
            {
                if (vm.XemChiTietCommand.CanExecute(null))
                {
                    vm.XemChiTietCommand.Execute(null);
                }
            }
        }
    }
}