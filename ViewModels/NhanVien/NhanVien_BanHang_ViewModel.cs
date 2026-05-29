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

namespace QLCuaHangThuCung.ViewModels.NhanViens
{
    public class CartItem
    {
        public string MaMatHang { get; set; }
        public string TenMatHang { get; set; }
        public string LoaiMatHang { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public partial class NhanVien_BanHang_ViewModel : ObservableObject
    {
        [ObservableProperty] private ObservableCollection<SanPham> danhSachSanPham = new();
        [ObservableProperty] private ObservableCollection<ThuCung> danhSachThuCung = new();
        [ObservableProperty] private ObservableCollection<DichVu> danhSachDichVu = new();
        [ObservableProperty] private ObservableCollection<KhuyenMai> danhSachKhuyenMai = new();
        [ObservableProperty] private ObservableCollection<KhachHang> danhSachKhachHang = new();

        [ObservableProperty] private SanPham sanPhamDuocChon;
        [ObservableProperty] private ThuCung thuCungDuocChon;
        [ObservableProperty] private DichVu dichVuDuocChon;
        [ObservableProperty] private KhachHang khachHangDuocChon;

        private KhuyenMai khuyenMaiDuocChon;
        public KhuyenMai KhuyenMaiDuocChon
        {
            get => khuyenMaiDuocChon;
            set
            {
                if (SetProperty(ref khuyenMaiDuocChon, value))
                    OnPropertyChanged(nameof(TongTien));
            }
        }

        [ObservableProperty] private int soLuongThem = 1;
        [ObservableProperty] private ObservableCollection<CartItem> gioHang = new();
        [ObservableProperty] private string maHoaDonMoi = "";
        [ObservableProperty] private DateTime ngayLap = DateTime.Now;
        [ObservableProperty] private string tenNhanVienDangDung = "";
        [ObservableProperty] private bool laKhachHang = true;
        [ObservableProperty] private string keywordTim = "";
        [ObservableProperty] private bool hasError = false;
        [ObservableProperty] private string errorMessage = "";

        public ObservableCollection<SanPham> DanhSachSanPhamLoc
        {
            get
            {
                if (string.IsNullOrWhiteSpace(KeywordTim))
                    return DanhSachSanPham;

                var keyword = KeywordTim.ToLower();
                return new ObservableCollection<SanPham>(
                    DanhSachSanPham.Where(x => x.TenSP.ToLower().Contains(keyword))
                );
            }
        }

        public decimal TongTien
        {
            get
            {
                decimal tamTinh = GioHang.Sum(x => x.ThanhTien);
                if (KhuyenMaiDuocChon != null && KhuyenMaiDuocChon.PhanTram > 0)
                {
                    decimal giamGia = tamTinh * (KhuyenMaiDuocChon.PhanTram / 100m);
                    return tamTinh - giamGia;
                }
                return tamTinh;
            }
        }

        public decimal TamTinhTruocGiam
        {
            get => GioHang.Sum(x => x.ThanhTien);
        }

        public NhanVien_BanHang_ViewModel()
        {
            TaoMaHoaDonTuDong();
            LoadDataFromDatabase();
            LayThongTinNhanVien();
            KhachHangDuocChon = null;
            KhuyenMaiDuocChon = null;
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                RoleManager.CheckPermission("ViewProducts");

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    string querySP = "SELECT MaSP, TenSP, SoLuong, Gia FROM SANPHAM ORDER BY TenSP";
                    using (SqlCommand cmd = new SqlCommand(querySP, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachSanPham.Add(new SanPham
                            {
                                MaSP = r["MaSP"].ToString(),
                                TenSP = r["TenSP"].ToString(),
                                SoLuong = Convert.ToInt32(r["SoLuong"]),
                                Gia = Convert.ToDecimal(r["Gia"])
                            });
                        }
                    }

                    string queryTC = @"
                        SELECT MaTC, TenTC, Tuoi, MauSac, Gia 
                        FROM THUCUNG 
                        WHERE TrangThai = N'Còn hàng'
                        ORDER BY TenTC
                    ";
                    using (SqlCommand cmd = new SqlCommand(queryTC, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachThuCung.Add(new ThuCung
                            {
                                MaTC = r["MaTC"].ToString(),
                                TenTC = r["TenTC"].ToString(),
                                Tuoi = Convert.ToInt32(r["Tuoi"]),
                                MauSac = r["MauSac"].ToString(),
                                Gia = Convert.ToDecimal(r["Gia"])
                            });
                        }
                    }

                    string queryDV = "SELECT MaDV, TenDV, DonGia FROM DICHVU ORDER BY TenDV";
                    using (SqlCommand cmd = new SqlCommand(queryDV, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachDichVu.Add(new DichVu
                            {
                                MaDV = r["MaDV"].ToString(),
                                TenDV = r["TenDV"].ToString(),
                                DonGia = Convert.ToDecimal(r["DonGia"])
                            });
                        }
                    }

                    string queryKM = @"
                        SELECT MaKM, TenKM, PhanTram 
                        FROM KHUYENMAI 
                        WHERE TrangThai = N'Đang áp dụng'
                        AND CAST(GETDATE() AS DATE) BETWEEN NgayBD AND NgayKT
                        ORDER BY TenKM
                    ";
                    using (SqlCommand cmd = new SqlCommand(queryKM, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        DanhSachKhuyenMai.Add(new KhuyenMai
                        {
                            MaKM = "",
                            TenKM = "--- Không áp dụng ---",
                            PhanTram = 0
                        });
                        while (r.Read())
                        {
                            DanhSachKhuyenMai.Add(new KhuyenMai
                            {
                                MaKM = r["MaKM"].ToString(),
                                TenKM = r["TenKM"].ToString(),
                                PhanTram = Convert.ToDecimal(r["PhanTram"])
                            });
                        }
                    }

                    string queryKH = "SELECT MaKH, TenKH, SDT FROM KHACHHANG ORDER BY TenKH";
                    using (SqlCommand cmd = new SqlCommand(queryKH, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            DanhSachKhachHang.Add(new KhachHang
                            {
                                MaKH = r["MaKH"].ToString(),
                                TenKH = r["TenKH"].ToString(),
                                SDT = r["SDT"].ToString()
                            });
                        }
                    }

                    KhuyenMaiDuocChon = DanhSachKhuyenMai.FirstOrDefault();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError($"Lỗi quyền: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi tải danh mục: {ex.Message}");
            }
        }

        private void LayThongTinNhanVien()
        {
            try
            {
                if (RoleManager.LoggedInUser != null)
                {
                    TenNhanVienDangDung = RoleManager.LoggedInUser.TenNV;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi lấy thông tin NV: {ex.Message}");
            }
        }

        private void TaoMaHoaDonTuDong()
        {
            NgayLap = DateTime.Now;
            string maMoi = "";

            try
            {
                object result = DatabaseHelper.ExecuteScalar("SELECT MAX(MaHD) FROM HOADON");

                if (result != null && result != DBNull.Value && !string.IsNullOrEmpty(result.ToString()))
                {
                    string maMaxHienTai = result.ToString();
                    string phanSoStr = maMaxHienTai.Substring(2);

                    if (int.TryParse(phanSoStr, out int soHienTai))
                    {
                        int soMoi = soHienTai + 1;
                        maMoi = "HD" + soMoi.ToString("D2");
                    }
                }
                else
                {
                    maMoi = "HD01";
                }
            }
            catch (Exception ex)
            {
                maMoi = "HD" + DateTime.Now.ToString("ddHHmmss");
                System.Diagnostics.Debug.WriteLine($"Lỗi tạo mã HD: {ex.Message}");
            }

            MaHoaDonMoi = maMoi;
        }

        [RelayCommand]
        public void ThemVaoGio()
        {
            try
            {
                RoleManager.CheckPermission("EditInvoices");

                if (SoLuongThem <= 0)
                {
                    ShowError("Số lượng phải lớn hơn 0!");
                    return;
                }

                CartItem itemMoi = null;

                if (SanPhamDuocChon != null)
                {
                    if (SoLuongThem > SanPhamDuocChon.SoLuong)
                    {
                        ShowError($"Sản phẩm chỉ còn {SanPhamDuocChon.SoLuong} cái!");
                        return;
                    }
                    itemMoi = new CartItem
                    {
                        MaMatHang = SanPhamDuocChon.MaSP,
                        TenMatHang = SanPhamDuocChon.TenSP,
                        LoaiMatHang = "SanPham",
                        SoLuong = SoLuongThem,
                        DonGia = SanPhamDuocChon.Gia
                    };
                }
                else if (ThuCungDuocChon != null)
                {
                    itemMoi = new CartItem
                    {
                        MaMatHang = ThuCungDuocChon.MaTC,
                        TenMatHang = ThuCungDuocChon.TenTC,
                        LoaiMatHang = "ThuCung",
                        SoLuong = 1,
                        DonGia = ThuCungDuocChon.Gia
                    };
                }
                else if (DichVuDuocChon != null)
                {
                    itemMoi = new CartItem
                    {
                        MaMatHang = DichVuDuocChon.MaDV,
                        TenMatHang = DichVuDuocChon.TenDV,
                        LoaiMatHang = "DichVu",
                        SoLuong = SoLuongThem,
                        DonGia = DichVuDuocChon.DonGia
                    };
                }

                if (itemMoi == null)
                {
                    ShowError("Vui lòng chọn một mặt hàng!");
                    return;
                }

                var itemTonTai = GioHang.FirstOrDefault(x =>
                    x.MaMatHang == itemMoi.MaMatHang &&
                    x.LoaiMatHang == itemMoi.LoaiMatHang
                );

                if (itemTonTai != null)
                {
                    if (itemTonTai.LoaiMatHang == "ThuCung")
                    {
                        ShowError("Thú cưng này đã được thêm rồi!");
                        return;
                    }
                    itemTonTai.SoLuong += itemMoi.SoLuong;
                }
                else
                {
                    GioHang.Add(itemMoi);
                }

                SanPhamDuocChon = null;
                ThuCungDuocChon = null;
                DichVuDuocChon = null;
                SoLuongThem = 1;
                HasError = false;

                OnPropertyChanged(nameof(TongTien));
                OnPropertyChanged(nameof(TamTinhTruocGiam));
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi: {ex.Message}");
            }
        }

        [RelayCommand]
        public void XoaKhoiGio(CartItem item)
        {
            if (item != null)
            {
                GioHang.Remove(item);
                OnPropertyChanged(nameof(TongTien));
                OnPropertyChanged(nameof(TamTinhTruocGiam));
            }
        }

        [RelayCommand]
        public void HuyHoaDon()
        {
            if (GioHang.Count == 0)
            {
                ShowError("Không có hóa đơn để hủy!");
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy bỏ hóa đơn này?",
                "Xác nhận hủy",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                XoaSachForm();
                MessageBox.Show("Hóa đơn đã được hủy", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        [RelayCommand]
        public void XacNhanHoaDon()
        {
            try
            {
                RoleManager.CheckPermission("AddInvoices");

                if (GioHang.Count == 0)
                {
                    ShowError("Giỏ hàng trống!");
                    return;
                }

                if (LaKhachHang && KhachHangDuocChon == null)
                {
                    ShowError("Vui lòng chọn khách hàng!");
                    return;
                }

                var confirmResult = MessageBox.Show(
                    $"Tổng thanh toán: {TongTien:N0} VNĐ\nBạn chắc chắn?",
                    "Xác nhận thanh toán",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (confirmResult != MessageBoxResult.Yes)
                    return;

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string queryHD = @"
                                INSERT INTO HOADON (MaHD, MaNV, MaKH, MaKM, NgayLap, TongTien)
                                VALUES (@MaHD, @MaNV, @MaKH, @MaKM, @NgayLap, @TongTien)
                            ";

                            using (SqlCommand cmd = new SqlCommand(queryHD, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@MaHD", MaHoaDonMoi);
                                cmd.Parameters.AddWithValue("@MaNV", RoleManager.LoggedInUser?.MaNV ?? "NV01");
                                cmd.Parameters.AddWithValue("@MaKH", LaKhachHang && KhachHangDuocChon != null ? KhachHangDuocChon.MaKH : (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@MaKM", !string.IsNullOrEmpty(KhuyenMaiDuocChon?.MaKM) ? KhuyenMaiDuocChon.MaKM : (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@NgayLap", NgayLap);
                                cmd.Parameters.AddWithValue("@TongTien", TongTien);

                                cmd.ExecuteNonQuery();
                            }

                            foreach (var item in GioHang)
                            {
                                string queryCT = "";
                                if (item.LoaiMatHang == "SanPham")
                                {
                                    queryCT = @"
                                        INSERT INTO CT_HOADON_SP (MaHD, MaSP, SoLuong, DonGia)
                                        VALUES (@MaHD, @MaMH, @SL, @DonGia)
                                    ";
                                }
                                else if (item.LoaiMatHang == "ThuCung")
                                {
                                    queryCT = @"
                                        INSERT INTO CT_HOADON_TC (MaHD, MaTC, DonGia)
                                        VALUES (@MaHD, @MaMH, @DonGia)
                                    ";
                                }
                                else if (item.LoaiMatHang == "DichVu")
                                {
                                    queryCT = @"
                                        INSERT INTO CT_HOADON_DV (MaHD, MaDV, SoLuong, DonGia)
                                        VALUES (@MaHD, @MaMH, @SL, @DonGia)
                                    ";
                                }

                                using (SqlCommand cmd = new SqlCommand(queryCT, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@MaHD", MaHoaDonMoi);
                                    cmd.Parameters.AddWithValue("@MaMH", item.MaMatHang);
                                    cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                                    if (item.LoaiMatHang != "ThuCung")
                                    {
                                        cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                    }
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                            MessageBox.Show(
                                $"Lập hóa đơn thành công!\nMã: {MaHoaDonMoi}\nTổng: {TongTien:N0} VNĐ",
                                "Thành công",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information
                            );

                            XoaSachForm();
                        }
                        catch (Exception exInner)
                        {
                            trans.Rollback();
                            throw exInner;
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi: {ex.Message}");
            }
        }

        [RelayCommand]
        public void OnKeywordChanged()
        {
            OnPropertyChanged(nameof(DanhSachSanPhamLoc));
        }

        private void XoaSachForm()
        {
            GioHang.Clear();
            KhachHangDuocChon = null;
            KhuyenMaiDuocChon = DanhSachKhuyenMai.FirstOrDefault();
            SoLuongThem = 1;
            LaKhachHang = true;
            KeywordTim = "";
            TaoMaHoaDonTuDong();
            HasError = false;
            OnPropertyChanged(nameof(TongTien));
            OnPropertyChanged(nameof(TamTinhTruocGiam));
        }

        private void ShowError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }
    }
}
