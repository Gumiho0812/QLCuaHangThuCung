using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;
using QLCuaHangThuCung.Models;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public partial class Admin_CTSP_ViewModel : ObservableObject
    {
        public ObservableCollection<SanPham> DanhSachSanPham { get; set; } = new ObservableCollection<SanPham>();

        public ObservableCollection<LoaiSPHienThi> DanhSachLoaiSP { get; set; } = new ObservableCollection<LoaiSPHienThi>();

        [ObservableProperty]
        private string _maSP;

        [ObservableProperty]
        private string _maLSP;

        [ObservableProperty]
        private string _tenSP;

        [ObservableProperty]
        private decimal _gia;

        [ObservableProperty]
        private int _soLuong;

        [ObservableProperty]
        private SanPham _sanPhamDuocChon;

        // Hàm khởi tạo (Constructor)
        public Admin_CTSP_ViewModel()
        {
            LoadDanhSachLoaiSP();
            LoadData();
        }

        [RelayCommand]
        public void LoadData()
        {
            try
            {
                DanhSachSanPham.Clear();
                string query = "SELECT MaSP, MaLSP, TenSP, Gia, SoLuong FROM SANPHAM";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    DanhSachSanPham.Add(new SanPham
                    {
                        MaSP = row["MaSP"].ToString().Trim(),
                        MaLSP = row["MaLSP"].ToString().Trim(),
                        TenSP = row["TenSP"].ToString(),
                        Gia = Convert.ToDecimal(row["Gia"]),
                        SoLuong = Convert.ToInt32(row["SoLuong"])
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Thông báo lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDanhSachLoaiSP()
        {
            try
            {
                DanhSachLoaiSP.Clear();
                string query = "SELECT MaLSP, TenLSP FROM LOAISANPHAM";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    DanhSachLoaiSP.Add(new LoaiSPHienThi
                    {
                        MaLSP = row["MaLSP"].ToString().Trim(),
                        TenLSP = row["TenLSP"].ToString().Trim()
                    });
                }
            }
            catch { }
        }

        [RelayCommand]
        public void Them()
        {
            int nextId = DanhSachSanPham.Count + 1;
            string newMaSP = nextId < 10 ? $"SP0{nextId}" : $"SP{nextId}";

            MaSP = newMaSP;
            TenSP = "Sản Phẩm Mới";
            Gia = 0;
            SoLuong = 0;

            if (DanhSachLoaiSP.Count > 0)
            {
                MaLSP = DanhSachLoaiSP[0].MaLSP;
            }
            else
            {
                MaLSP = "";
            }

            SanPhamDuocChon = null;
            MessageBox.Show($"Đã khởi tạo Form Thêm Mới với Mã tự động: [{newMaSP}].\nMời ông nhập thông tin rồi bấm nút 'Cập Nhật' để lưu vào DB!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        public void Sua()
        {
            if (string.IsNullOrWhiteSpace(MaSP))
            {
                MessageBox.Show("Mã sản phẩm không được trống!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(TenSP))
            {
                MessageBox.Show("Tên sản phẩm không được trống!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(MaLSP))
            {
                MessageBox.Show("Vui lòng chọn Loại Sản Phẩm từ danh sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string checkQuery = "SELECT COUNT(*) FROM SANPHAM WHERE MaSP = @MaSP";
                bool isExist = false;

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaSP", MaSP);
                        isExist = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    }

                    string actionQuery = isExist
                        ? "UPDATE SANPHAM SET MaLSP = @MaLSP, TenSP = @TenSP, Gia = @Gia, SoLuong = @SoLuong WHERE MaSP = @MaSP"
                        : "INSERT INTO SANPHAM (MaSP, MaLSP, TenSP, Gia, SoLuong) VALUES (@MaSP, @MaLSP, @TenSP, @Gia, @SoLuong)";

                    using (SqlCommand cmd = new SqlCommand(actionQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSP", MaSP.Trim());
                        cmd.Parameters.AddWithValue("@MaLSP", MaLSP.Trim());
                        cmd.Parameters.AddWithValue("@TenSP", TenSP);
                        cmd.Parameters.AddWithValue("@Gia", Gia);
                        cmd.Parameters.AddWithValue("@SoLuong", SoLuong);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Ghi nhận thông tin sản phẩm [{MaSP}] xuống Database thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
                XoaForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi ghi dữ liệu: {ex.Message}", "Lỗi hệ thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Lệnh XÓA sản phẩm
        [RelayCommand]
        public void Xoa()
        {
            try
            {
                if (string.IsNullOrEmpty(MaSP))
                {
                    MessageBox.Show("Vui lòng chọn một sản phẩm cần xóa từ lưới dữ liệu!");
                    return;
                }

                var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm {MaSP} khỏi hệ thống không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    string query = "DELETE FROM SANPHAM WHERE MaSP = @MaSP";
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@MaSP", MaSP)
                    };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Xóa sản phẩm thành công!");
                    LoadData();
                    XoaForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa: {ex.Message}\n(Lưu ý: Không thể xóa sản phẩm đã có lịch sử hóa đơn mua bán!)", "Ràng buộc hệ thống", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        partial void OnSanPhamDuocChonChanged(SanPham value)
        {
            if (value != null)
            {
                MaSP = value.MaSP;
                MaLSP = value.MaLSP;
                TenSP = value.TenSP;
                Gia = value.Gia;
                SoLuong = value.SoLuong;
            }
        }

        private void XoaForm()
        {
            MaSP = string.Empty;
            MaLSP = string.Empty;
            TenSP = string.Empty;
            Gia = 0;
            SoLuong = 0;
            SanPhamDuocChon = null;
        }

        public ObservableCollection<System.Dynamic.ExpandoObject> DanhSachHoaDon { get; set; } = new ObservableCollection<System.Dynamic.ExpandoObject>();

        [RelayCommand]
        public void ChayCursorDongBo()
        {
            try
            {
                string query = "EXEC sp_DongBoTongTienHoaDon";
                DatabaseHelper.ExecuteNonQuery(query);
                MessageBox.Show("Kích hoạt Cursor thành công! Tổng tiền các hóa đơn đã được tính toán đồng bộ lại ngầm định.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadDataDynamic();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chạy Cursor: {ex.Message}");
            }
        }

        private void LoadDataDynamic()
        {
            try
            {
                DanhSachHoaDon.Clear();
                string query = "SELECT MaHD, MaNV, NgayLap, TongTien FROM HOADON";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    dynamic obj = new System.Dynamic.ExpandoObject();
                    var dict = (System.Collections.Generic.IDictionary<string, object>)obj;
                    dict["MaHD"] = row["MaHD"].ToString();
                    dict["MaNV"] = row["MaNV"].ToString();
                    dict["NgayLap"] = Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM/yyyy HH:mm");
                    dict["TongTien"] = Convert.ToDecimal(row["TongTien"]);
                    DanhSachHoaDon.Add(obj);
                }
            }
            catch { }
        }
    }

    public class LoaiSPHienThi
    {
        public string MaLSP { get; set; }
        public string TenLSP { get; set; }
        public string MaLSP_TenLSP => $"{MaLSP} - {TenLSP}";
    }
}