using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics; // Dùng cho Debug.WriteLine
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Data.SqlClient;
using QLCuaHangThuCung.Helpers;

namespace QLCuaHangThuCung.ViewModels.Admin
{
    public partial class Admin_ChiTietHD_ViewModel : ObservableObject
    {
        [ObservableProperty] private string _maHD;
        [ObservableProperty] private DateTime _ngayLap;
        [ObservableProperty] private string _tenKH;
        [ObservableProperty] private string _tenNV;
        [ObservableProperty] private string _maKM;
        [ObservableProperty] private decimal _tongTien;

        public ObservableCollection<CT_SanPham_HienThi> ChiTietSanPham { get; set; } = new();
        public ObservableCollection<CT_ThuCung_HienThi> ChiTietThuCung { get; set; } = new();
        public ObservableCollection<CT_DichVu_HienThi> ChiTietDichVu { get; set; } = new();

        public Admin_ChiTietHD_ViewModel()
        {
        }

        public Admin_ChiTietHD_ViewModel(string maHDTarget)
        {
            if (string.IsNullOrWhiteSpace(maHDTarget)) return;

            this.MaHD = maHDTarget.Trim();

            LoadThongTinChung();
            LoadTabSanPham();
            LoadTabThuCung();
            LoadTabDichVu();
        }

        private void LoadThongTinChung()
        {
            try
            {
                string query = @"
                    SELECT hd.MaHD, hd.NgayLap, hd.TongTien, hd.MaKM,
                           nv.TenNV, 
                           ISNULL(kh.TenKH, N'Khách vãng lai') AS TenKH
                    FROM HOADON hd
                    LEFT JOIN NHANVIEN nv ON hd.MaNV = nv.MaNV
                    LEFT JOIN KHACHHANG kh ON hd.MaKH = kh.MaKH
                    WHERE RTRIM(hd.MaHD) = @MaHD";

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaHD", MaHD);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                DataRow row = dt.Rows[0];
                                NgayLap = Convert.ToDateTime(row["NgayLap"]);
                                TongTien = Convert.ToDecimal(row["TongTien"]);
                                TenNV = row["TenNV"].ToString();
                                TenKH = row["TenKH"].ToString();

                                var km = row["MaKM"].ToString();
                                MaKM = string.IsNullOrEmpty(km) ? "Không áp dụng" : km;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thông tin chung hóa đơn: {ex.Message}", "Lỗi SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTabSanPham()
        {
            try
            {
                ChiTietSanPham.Clear();
                string query = @"
                    SELECT ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia
                    FROM CT_HOADON_SP ct
                    INNER JOIN SANPHAM sp ON ct.MaSP = sp.MaSP
                    WHERE ct.MaHD = @MaHD";

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaHD", MaHD);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            foreach (DataRow row in dt.Rows)
                            {
                                ChiTietSanPham.Add(new CT_SanPham_HienThi
                                {
                                    MaSP = row["MaSP"].ToString().Trim(),
                                    TenSP = row["TenSP"].ToString(),
                                    SoLuong = Convert.ToInt32(row["SoLuong"]),
                                    DonGia = Convert.ToDecimal(row["DonGia"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi LoadTabSanPham: {ex.Message}");
            }
        }

        private void LoadTabThuCung()
        {
            try
            {
                ChiTietThuCung.Clear();
                string query = @"
                    SELECT ct.MaTC, tc.TenTC, tc.GioiTinh, tc.Tuoi, tc.MauSac, ct.DonGia
                    FROM CT_HOADON_TC ct
                    INNER JOIN THUCUNG tc ON ct.MaTC = tc.MaTC
                    WHERE ct.MaHD = @MaHD";

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaHD", MaHD);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            foreach (DataRow row in dt.Rows)
                            {
                                ChiTietThuCung.Add(new CT_ThuCung_HienThi
                                {
                                    MaTC = row["MaTC"].ToString().Trim(),
                                    TenTC = row["TenTC"].ToString(),
                                    GioiTinh = row["GioiTinh"] != DBNull.Value ? row["GioiTinh"].ToString() : "Không rõ",
                                    Tuoi = row["Tuoi"] != DBNull.Value ? row["Tuoi"].ToString() : "N/A",
                                    MauSac = row["MauSac"] != DBNull.Value ? row["MauSac"].ToString() : "",
                                    DonGia = Convert.ToDecimal(row["DonGia"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi LoadTabThuCung: {ex.Message}");
            }
        }

        private void LoadTabDichVu()
        {
            try
            {
                ChiTietDichVu.Clear();
                string query = @"
                    SELECT ct.MaDV, dv.TenDV, ct.SoLuong, ct.DonGia
                    FROM CT_HOADON_DV ct
                    INNER JOIN DICHVU dv ON ct.MaDV = dv.MaDV
                    WHERE ct.MaHD = @MaHD";

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaHD", MaHD);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            foreach (DataRow row in dt.Rows)
                            {
                                ChiTietDichVu.Add(new CT_DichVu_HienThi
                                {
                                    MaDV = row["MaDV"].ToString().Trim(),
                                    TenDV = row["TenDV"].ToString(),
                                    SoLuong = Convert.ToInt32(row["SoLuong"]),
                                    DonGia = Convert.ToDecimal(row["DonGia"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi LoadTabDichVu: {ex.Message}");
            }
        }
    }

    public class CT_SanPham_HienThi
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public class CT_ThuCung_HienThi
    {
        public string MaTC { get; set; }
        public string TenTC { get; set; }
        public string GioiTinh { get; set; }
        public string Tuoi { get; set; }
        public string MauSac { get; set; }
        public decimal DonGia { get; set; }
    }

    public class CT_DichVu_HienThi
    {
        public string MaDV { get; set; }
        public string TenDV { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }
}