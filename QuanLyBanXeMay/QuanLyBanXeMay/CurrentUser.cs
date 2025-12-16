using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanXeMay
{
    public static class CurrentUser
    {
        public static string MaNhanVien { get; set; }
        public static string TenDangNhap { get; set; }
        public static string MaVaiTro { get; set; }
        public static string TenVaiTro { get; set; }
        
        // Kiểm tra quyền
        public static bool IsChuCuaHang()
        {
            return MaVaiTro == "VT001" || TenVaiTro == "Chủ cửa hàng";
        }
        
        public static bool IsQuanLy()
        {
            return MaVaiTro == "VT002" || TenVaiTro == "Quản lý";
        }
        
        public static bool IsNhanVien()
        {
            return MaVaiTro == "VT003" || TenVaiTro == "Nhân viên bán hàng";
        }
    }
}
