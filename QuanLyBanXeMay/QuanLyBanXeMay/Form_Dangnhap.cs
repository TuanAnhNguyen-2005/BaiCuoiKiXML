using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using System.Data.SqlClient;

namespace QuanLyBanXeMay
{
    public partial class Form_Dangnhap : Form
    {
        // Chuỗi kết nối SQL Server cho hệ thống quản lý bán xe máy
        // Đọc từ App.config (MotoStoreDb) bằng DbConfig. Nếu không có, dùng fallback.
        private string connectionString;

        public Form_Dangnhap()
        {
            InitializeComponent();
            connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Integrated Security=True;TrustServerCertificate=True";
        }

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy cả mã và tên vai trò, gán vào ComboBox (hiển thị tên, giá trị là mã)
                    string query = "SELECT MaVaiTro, TenVaiTro FROM VaiTro";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cobvaitro.DataSource = dt;
                        cobvaitro.DisplayMember = "TenVaiTro";
                        cobvaitro.ValueMember = "MaVaiTro";
                    }
                }

                if (cobvaitro.Items.Count > 0)
                {
                    cobvaitro.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải vai trò: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Small helper to test DB connection and basic schema presence
        private bool TestDatabaseConnection(out string message)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Quick check that required tables exist by reading one known table
                    string check = "SELECT TOP 1 MaVaiTro FROM VaiTro";
                    using (SqlCommand cmd = new SqlCommand(check, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        message = "Kết nối cơ sở dữ liệu thành công.";
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = txttendangnhap.Text;
            string password = txtmatkhau.Text;

            if (cobvaitro.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedRoleCode = cobvaitro.SelectedValue?.ToString();
            string selectedRoleName = cobvaitro.Text;
            if (string.IsNullOrEmpty(selectedRoleCode))
            {
                MessageBox.Show("Vui lòng chọn vai trò!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Truy vấn để kiểm tra thông tin đăng nhập
                    // So khớp tên đăng nhập, mật khẩu và mã vai trò, đồng thời lấy MaNhanVien
                    string query = @"
                        SELECT tk.MaTaiKhoan, tk.TenDangNhap, tk.MatKhau, tk.MaVaiTro, vt.TenVaiTro, nv.MaNhanVien
                        FROM TaiKhoan tk
                        INNER JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                        LEFT JOIN NhanVien nv ON tk.MaTaiKhoan = nv.MaTaiKhoan
                        WHERE LTRIM(RTRIM(LOWER(tk.TenDangNhap))) = LTRIM(RTRIM(LOWER(@Username)))
                          AND LTRIM(RTRIM(LOWER(tk.MatKhau))) = LTRIM(RTRIM(LOWER(@Password)))
                          AND tk.MaVaiTro = @RoleCode";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@RoleCode", selectedRoleCode);

                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Lưu thông tin người dùng vào CurrentUser
                            CurrentUser.TenDangNhap = reader["TenDangNhap"]?.ToString();
                            CurrentUser.MaNhanVien = reader["MaNhanVien"]?.ToString();
                            CurrentUser.MaVaiTro = reader["MaVaiTro"]?.ToString();
                            CurrentUser.TenVaiTro = reader["TenVaiTro"]?.ToString();
                            
                            MessageBox.Show($"Đăng nhập thành công với vai trò: {selectedRoleName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Form_QuanLy formQuanLy = new Form_QuanLy();
                            formQuanLy.Show();  // Hiển thị form quản lý
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Tên đăng nhập, mật khẩu hoặc vai trò không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        // Khi form được load, gọi LoadRoles để nạp các vai trò
        private void Form_Dangnhap_Load(object sender, EventArgs e)
        {
            // Ensure roles loaded and test DB connection once at startup
            LoadRoles();
            if (!TestDatabaseConnection(out string msg))
            {
                MessageBox.Show("Không thể kết nối tới cơ sở dữ liệu QuanLyBanXeMay: " + msg, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form_Dangnhap_Load_1(object sender, EventArgs e)
        {
            // Keep for compatibility with designer-generated event
            LoadRoles();
        }
    }
}
