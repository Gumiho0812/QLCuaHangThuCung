using System;
using System.Collections.Generic;

namespace QLCuaHangThuCung.Helpers
{
    public enum UserRole
    {
        Admin = 1,
        NhanVien = 2,
        //KeToan = 3
    }

    public class CurrentUser
    {
        public string MaNV { get; set; }
        public string TenDangNhap { get; set; }
        public string TenNV { get; set; }
        public UserRole Role { get; set; }
    }

    public static class RoleManager
    {
        public static CurrentUser LoggedInUser { get; set; }

        public static Dictionary<UserRole, HashSet<string>> Permissions = new()
        {
            {
                UserRole.Admin, new HashSet<string>
                {
                    "ViewDashboard", "ViewCustomers", "AddCustomers", "EditCustomers", "DeleteCustomers",
                    "ViewProducts", "AddProducts", "EditProducts", "DeleteProducts", "EditPrice",
                    "ViewPets", "AddPets", "EditPets", "DeletePets",
                    "ViewEmployees", "AddEmployees", "EditEmployees", "DeleteEmployees",
                    "ViewInvoices", "AddInvoices", "EditInvoices", "DeleteInvoices",
                    "ViewServices", "AddServices", "EditServices", "DeleteServices",
                    "ViewPromotions", "AddPromotions", "EditPromotions", "DeletePromotions",
                    "ViewReports", "ExportReports"
                }
            },
            {
                UserRole.NhanVien, new HashSet<string>
                {
                    "ViewDashboard",
                    "ViewCustomers", "AddCustomers", "EditCustomers",
                    "ViewProducts",
                    "ViewPets", "AddPets", "EditPets",
                    "ViewInvoices", "AddInvoices", "EditInvoices",
                    "ViewServices",
                    "ViewPromotions",
                    "ViewReports"
                }
            },
            //{
                //UserRole.KeToan, new HashSet<string>
                //{
                //    "ViewDashboard",
                //    "ViewCustomers",
                //    "ViewProducts",
                //    "ViewPets",
                //    "ViewInvoices",
                //    "ViewServices",
                //    "ViewPromotions",
                //    "ViewReports", "ExportReports"
                //}
            //}
        };

        public static bool HasPermission(string permission)
        {
            if (LoggedInUser == null)
                return false;

            return Permissions[LoggedInUser.Role].Contains(permission);
        }

        public static bool HasPermission(UserRole role, string permission)
        {
            return Permissions.ContainsKey(role) && Permissions[role].Contains(permission);
        }

        public static void CheckPermission(string permission)
        {
            if (!HasPermission(permission))
                throw new UnauthorizedAccessException($"Bạn không có quyền thực hiện: {permission}");
        }

        public static bool IsAdmin() => LoggedInUser?.Role == UserRole.Admin;
        public static bool IsEmployee() => LoggedInUser?.Role == UserRole.NhanVien;
        //public static bool IsAccountant() => LoggedInUser?.Role == UserRole.KeToan;
    }
}
