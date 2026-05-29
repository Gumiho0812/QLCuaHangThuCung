using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using QLCuaHangThuCung.ViewModels.Admin;

namespace QLCuaHangThuCung.Views.Admin
{
    /// <summary>
    /// Interaction logic for Admin_ChiTietHD_View.xaml
    /// </summary>
    public partial class Admin_ChiTietHD_View : Window
    {
        public Admin_ChiTietHD_View(string maHD)
        {
            InitializeComponent();
            this.DataContext = new Admin_ChiTietHD_ViewModel(maHD);

        }
    }
}
