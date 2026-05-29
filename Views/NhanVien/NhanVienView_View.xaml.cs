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

namespace QLCuaHangThuCung.Views.NhanVien
{
    /// <summary>
    /// Interaction logic for NhanVienView_View.xaml
    /// </summary>
    public partial class NhanVienView_View : Window
    {
        public NhanVienView_View()
        {
            InitializeComponent();
            this.DataContext = new QLCuaHangThuCung.ViewModels.NhanViens.NhanVienView_ViewModel();
        }
    }
}
