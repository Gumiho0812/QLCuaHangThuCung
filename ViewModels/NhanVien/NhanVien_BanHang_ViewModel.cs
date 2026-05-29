using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;
using QLCuaHangThuCung.Models;
using QLCuaHangThuCung.Views.NhanVien;

namespace QLCuaHangThuCung.ViewModels.NhanViens
{
    public class CartItem
    {
        public string MaMatHang { get; set; }    // MaSP, MaTC hoặc MaDV
        public string TenMatHang { get; set; }   // Tên để hiển thị
        public string LoaiMatHang { get; set; }  // "SanPham", "ThuCung", "DichVu"
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public partial class NhanVien_BanHang_ViewModel : ObservableObject
    {
        [ObservableProperty] private ObservableCollection<SanPham> _danhSachSanPham = new();
        [ObservableProperty] private ObservableCollection<ThuCung> _danhSachThuCung = new();
        [ObservableProperty] private ObservableCollection<DichVu> _danhSachDichVu = new();
        [ObservableProperty] private ObservableCollection<KhuyenMai> _danhSachKhuyenMai = new();

        [ObservableProperty] private SanPham? _sanPhamDuocChon;
        [ObservableProperty] private ThuCung? _thuCungDuocChon;
        [ObservableProperty] private DichVu? _dichVuDuocChon;

        private KhuyenMai? _khuyenMaiDuocChon;
        public KhuyenMai? KhuyenMaiDuocChon
        {
            get => _khuyenMaiDuocChon;
            set
            {
                if (SetProperty(ref _khuyenMaiDuocChon, value))
                {
                    OnPropertyChanged(nameof(TongTien));
                }
            }
        }

        [ObservableProperty] private int _soLuongThem = 1;

        [ObservableProperty] private ObservableCollection<CartItem> _gioHang = new();
        [ObservableProperty] private string _maHoaDonMoi = "";
        [ObservableProperty] private DateTime _ngayLap = DateTime.Now;

        public decimal TongTien
        {
            get
            {
                decimal tamTinh = GioHang.Sum(x => x.ThanhTien);
                if (KhuyenMaiDuocChon != null)
                {
                    decimal giamGia = tamTinh * (KhuyenMaiDuocChon.PhanTram / (decimal)100.0);
                    return tamTinh - giamGia;
                }
                return tamTinh;
            }
        }

        public NhanVien_BanHang_ViewModel()
        {
            TaoMaHoaDonTuDong();
            LoadDataFromDatabase();
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string querySP = "SELECT MaSP, TenSP, SoLuong, Gia FROM SANPHAM";
                    using (SqlCommand cmd = new SqlCommand(querySP, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read()) DanhSachSanPham.Add(new SanPham { MaSP = r["MaSP"].ToString()!, TenSP = r["TenSP"].ToString()!, SoLuong = Convert.ToInt32(r["SoLuong"]), Gia = Convert.ToDecimal(r["Gia"]) });
                    }

                    string queryTC = "SELECT MaTC, TenTC, Tuoi, MauSac, Gia FROM THUCUNG WHERE TrangThai =N'Còn Hàng'";
                    using (SqlCommand cmd = new SqlCommand(queryTC, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read()) DanhSachThuCung.Add(new ThuCung { MaTC = r["MaTC"].ToString()!, TenTC = r["TenTC"].ToString()!, Tuoi = Convert.ToInt32(r["Tuoi"]), MauSac = r["MauSac"].ToString()!, Gia = Convert.ToDecimal(r["Gia"]) });
                    }

                    string queryDV = "SELECT MaDV, TenDV, DonGia FROM DICHVU";
                    using (SqlCommand cmd = new SqlCommand(queryDV, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read()) DanhSachDichVu.Add(new DichVu { MaDV = r["MaDV"].ToString()!, TenDV = r["TenDV"].ToString()!, DonGia = Convert.ToDecimal(r["DonGia"]) });
                    }

                    string queryKM = "SELECT MaKM, TenKM, PhanTram FROM KHUYENMAI WHERE NgayKT >= GETDATE()";
                    using (SqlCommand cmd = new SqlCommand(queryKM, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        DanhSachKhuyenMai.Add(new KhuyenMai { MaKM = "", TenKM = "--- Không áp dụng ---", PhanTram = 0 });
                        while (r.Read()) DanhSachKhuyenMai.Add(new KhuyenMai { MaKM = r["MaKM"].ToString()!, TenKM = r["TenKM"].ToString()!, PhanTram = (decimal)Convert.ToDouble(r["PhanTram"]) });
                    }
                    KhuyenMaiDuocChon = DanhSachKhuyenMai.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục hàng hóa: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TaoMaHoaDonTuDong()
        {
            NgayLap = DateTime.Now;

            string maMoi = "";

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT MAX(MaHD) FROM HOADON";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value && !string.IsNullOrEmpty(result.ToString()))
                        {
                            string maMaxHienTai = result.ToString()!;

                            string phanSoStr = maMaxHienTai.Substring(2);

                            if (int.TryParse(phanSoStr, out int soHienTai))
                            {
                                int soMoi = soHienTai + 1;
                                maMoi = "HD" + soMoi.ToString("D2");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                maMoi = "HD" + DateTime.Now.ToString("ddHHmmss");
                System.Diagnostics.Debug.WriteLine("Lỗi tự động tăng mã HD: " + ex.Message);
            }

            MaHoaDonMoi = maMoi;
        }

        // 4.(COMMANDS)

        /// <summary>
        /// Thêm mặt hàng đang chọn ở tab bất kỳ vào giỏ hàng
        /// </summary>
        [RelayCommand]
        private void ThemVaoGio()
        {
            if (SoLuongThem <= 0)
            {
                MessageBox.Show("Số lượng thêm phải lớn hơn 0!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CartItem? itemMoi = null;

            // Kiểm tra xem người dùng đang chọn hàng ở tab nào
            if (SanPhamDuocChon != null)
            {
                if (SoLuongThem > SanPhamDuocChon.SoLuong)
                {
                    MessageBox.Show("Số lượng trong kho không đủ bán!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                itemMoi = new CartItem { MaMatHang = SanPhamDuocChon.MaSP, TenMatHang = SanPhamDuocChon.TenSP, LoaiMatHang = "SanPham", SoLuong = SoLuongThem, DonGia = SanPhamDuocChon.Gia };
            }
            else if (ThuCungDuocChon != null)
            {
                // Thú cưng là cá thể độc nhất nên số lượng luôn luôn là 1
                itemMoi = new CartItem { MaMatHang = ThuCungDuocChon.MaTC, TenMatHang = ThuCungDuocChon.TenTC, LoaiMatHang = "ThuCung", SoLuong = 1, DonGia = ThuCungDuocChon.Gia };
            }
            else if (DichVuDuocChon != null)
            {
                itemMoi = new CartItem { MaMatHang = DichVuDuocChon.MaDV, TenMatHang = DichVuDuocChon.TenDV, LoaiMatHang = "DichVu", SoLuong = SoLuongThem, DonGia = DichVuDuocChon.DonGia };
            }

            if (itemMoi == null)
            {
                MessageBox.Show("Vui lòng click chọn 1 mặt hàng trong bảng trước khi thêm!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Nếu mặt hàng đã tồn tại trong giỏ (áp dụng cho sản phẩm/dịch vụ) thì cộng dồn số lượng
            var itemTonTai = GioHang.FirstOrDefault(x => x.MaMatHang == itemMoi.MaMatHang && x.LoaiMatHang == itemMoi.LoaiMatHang);
            if (itemTonTai != null)
            {
                if (itemTonTai.LoaiMatHang == "ThuCung")
                {
                    MessageBox.Show("Thú cưng này đã được thêm vào hóa đơn rồi!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                itemTonTai.SoLuong += itemMoi.SoLuong;
            }
            else
            {
                GioHang.Add(itemMoi);
            }

            // Giải phóng selection để tránh nhầm lẫn lần sau
            SanPhamDuocChon = null;
            ThuCungDuocChon = null;
            DichVuDuocChon = null;
            SoLuongThem = 1;

            // Cập nhật lại tổng tiền trên giao diện
            OnPropertyChanged(nameof(TongTien));
        }

        /// <summary>
        /// Xóa một dòng sản phẩm ra khỏi giỏ hàng
        /// </summary>
        [RelayCommand]
        private void XoaKhoiGio(CartItem item)
        {
            if (item != null)
            {
                GioHang.Remove(item);
                OnPropertyChanged(nameof(TongTien));
            }
        }

        /// <summary>
        /// Hủy toàn bộ giỏ hàng hiện tại để làm lại từ đầu
        /// </summary>
        [RelayCommand]
        private void HuyHoaDon()
        {
            if (GioHang.Count == 0) return;

            var result = MessageBox.Show("Bạn có chắc chắn muốn hủy bỏ hóa đơn này không?", "Xác nhận hủy", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                XoaSachForm();
            }
        }

        /// <summary>
        /// Thanh toán: Lưu Hóa đơn và các Chi tiết hóa đơn tương ứng vào SQL Server
        /// </summary>
        [RelayCommand]
        private void XacNhanHoaDon()
        {
            if (GioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống! Không thể lập hóa đơn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string queryHD = @"INSERT INTO HOADON (MaHD, NgayLap, TongTien, MaKM, MaNV, TrangThai) 
                                               VALUES (@MaHD, @NgayLap, @TongTien, @MaKM, @MaNV, N'Đã thanh toán')";

                            using (SqlCommand cmd = new SqlCommand(queryHD, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@MaHD", MaHoaDonMoi);
                                cmd.Parameters.AddWithValue("@NgayLap", NgayLap);
                                cmd.Parameters.AddWithValue("@TongTien", TongTien);
                                cmd.Parameters.AddWithValue("@MaKM", string.IsNullOrEmpty(KhuyenMaiDuocChon?.MaKM) ? DBNull.Value : KhuyenMaiDuocChon.MaKM);

                                cmd.Parameters.AddWithValue("@MaNV", "NV001");

                                cmd.ExecuteNonQuery();
                            }

                            // 2. Duyệt giỏ hàng để phân loại chèn vào các bảng Chi tiết tương ứng
                            foreach (var item in GioHang)
                            {
                                string queryCT = "";
                                if (item.LoaiMatHang == "SanPham")
                                {
                                    queryCT = "INSERT INTO CT_HOADON_SP (MaHD, MaSP, SoLuong, ThanhTien) VALUES (@MaHD, @MaMH, @SL, @ThanhTien)";
                                }
                                else if (item.LoaiMatHang == "ThuCung")
                                {
                                    queryCT = "INSERT INTO CT_HOADON_TC (MaHD, MaTC, ThanhTien) VALUES (@MaHD, @MaMH, @ThanhTien)";
                                }
                                else if (item.LoaiMatHang == "DichVu")
                                {
                                    queryCT = "INSERT INTO CT_HOADON_DV (MaHD, MaDV, SoLuong, ThanhTien) VALUES (@MaHD, @MaMH, @SL, @ThanhTien)";
                                }

                                using (SqlCommand cmd = new SqlCommand(queryCT, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@MaHD", MaHoaDonMoi);
                                    cmd.Parameters.AddWithValue("@MaMH", item.MaMatHang);
                                    if (item.LoaiMatHang != "ThuCung")
                                    {
                                        cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    }
                                    cmd.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                            MessageBox.Show($"Lập hóa đơn thành công! Mã hóa đơn: {MaHoaDonMoi}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                            XoaSachForm();
                            DanhSachSanPham.Clear();
                            DanhSachThuCung.Clear();
                            DanhSachDichVu.Clear();
                            DanhSachKhuyenMai.Clear();
                            LoadDataFromDatabase();
                        }
                        catch (Exception exInner)
                        {
                            trans.Rollback();
                            throw new Exception("Lỗi chi tiết SQL: " + exInner.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thất bại khi lập hóa đơn: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void XoaSachForm()
        {
            GioHang.Clear();
            KhuyenMaiDuocChon = DanhSachKhuyenMai.FirstOrDefault();
            SoLuongThem = 1;
            TaoMaHoaDonTuDong();
            OnPropertyChanged(nameof(TongTien));
        }
    }
}