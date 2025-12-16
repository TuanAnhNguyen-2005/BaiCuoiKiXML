using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Xml.Linq;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Xml;
using System.Xml.Xsl;

namespace QuanLyBanXeMay
{
    public partial class Form_QLTaiKhoan : Form
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        // Dùng cùng thông tin với App.config
        private string connectionString;

        public Form_QLTaiKhoan()
        {
            InitializeComponent();
            connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Integrated Security=True;TrustServerCertificate=True";
            
            // Thêm background gradient
            this.Paint += Form_QLTaiKhoan_Paint;
        }

        private void Form_QLTaiKhoan_Paint(object sender, PaintEventArgs e)
        {
            // Vẽ gradient background từ cam nhạt đến trắng
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(255, 255, 240, 230), // Cam nhạt
                Color.White, // Trắng
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        // Biến để lưu mã tài khoản đang được chọn để sửa
        private string currentMaTaiKhoan = null;

        private void dgvtaikhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào một hàng hợp lệ
            if (e.RowIndex >= 0)
            {
                // Lấy dữ liệu từ dòng được chọn trong DataGridView
                DataGridViewRow row = dgvtaikhoan.Rows[e.RowIndex];

                // Lưu mã tài khoản hiện tại
                currentMaTaiKhoan = row.Cells["MaTaiKhoan"].Value?.ToString();

                // 1. TextBox: Tên đăng nhập
                txtendangnhap.Text = row.Cells["TenDangNhap"].Value?.ToString();

                // 2. TextBox: Mật khẩu
                txtmatkhau.Text = row.Cells["MatKhau"].Value?.ToString();

                // 3. ComboBox: Mã vai trò
                if (row.Cells["MaVaiTro"].Value != null)
                {
                    string maVaiTro = row.Cells["MaVaiTro"].Value.ToString();

                    // Chọn giá trị trong ComboBox theo ValueMember
                    cmbvaitro.SelectedValue = maVaiTro;
                }
            }
        }

        private void LoadVaiTroComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT MaVaiTro, TenVaiTro FROM VaiTro"; // Bảng lưu danh sách vai trò
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                   cmbvaitro.DisplayMember = "TenVaiTro";
                   cmbvaitro.ValueMember = "MaVaiTro";
                   cmbvaitro.DataSource = dt; // Đổ danh sách vào ComboBox
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải dữ liệu vào ComboBox: {ex.Message}");
                }
            }
        }


        private void Form_QLTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadVaiTroComboBox();
            LoadDataFromDatabase();
            
            // Đăng ký sự kiện CellClick để xử lý khi người dùng click vào một hàng
            dgvtaikhoan.CellClick += dgvtaikhoan_CellClick;
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MaTaiKhoan, TenDangNhap, MatKhau, MaVaiTro FROM TaiKhoan ORDER BY MaTaiKhoan";
                    
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvtaikhoan.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu từ database: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các điều khiển
                string tenDangNhap = txtendangnhap.Text.Trim();
                string matKhau = txtmatkhau.Text.Trim();
                
                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(tenDangNhap))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (string.IsNullOrEmpty(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (cmbvaitro.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                string maVaiTro = cmbvaitro.SelectedValue.ToString(); // Lấy mã vai trò từ ComboBox

                // Sinh mã tài khoản tự động
                string maTaiKhoan = GenerateMaTaiKhoan();

                // Kiểm tra tên đăng nhập đã tồn tại chưa
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Kiểm tra tên đăng nhập trùng
                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    
                    // Thêm vào database
                    string insertQuery = "INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, MaVaiTro) VALUES (@MaTaiKhoan, @TenDangNhap, @MatKhau, @MaVaiTro)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                        insertCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        insertCmd.Parameters.AddWithValue("@MatKhau", matKhau);
                        insertCmd.Parameters.AddWithValue("@MaVaiTro", maVaiTro);
                        
                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Refresh DataGridView
                LoadDataFromDatabase();
                
                // Clear form
                txtendangnhap.Clear();
                txtmatkhau.Clear();
                cmbvaitro.SelectedIndex = -1;
                currentMaTaiKhoan = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateMaTaiKhoan()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MAX(CAST(SUBSTRING(MaTaiKhoan, 3, LEN(MaTaiKhoan) - 2) AS INT)) FROM TaiKhoan WHERE MaTaiKhoan LIKE 'TK%'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        int nextNumber = (result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
                        return $"TK{nextNumber:D3}";
                    }
                }
            }
            catch
            {
                return "TK001";
            }
        }


        // Phương thức chuyendoi() để xuất danh sách tài khoản ra HTML
        private void chuyendoi()
        {
            try
            {
                // Tạo file XML từ database trước
                TaoXML taoXML = new TaoXML();
                string sql = "SELECT * FROM TaiKhoan";
                taoXML.taoXML(sql, "TaiKhoan", "TaiKhoan.xml");
                
                string pathXML = Path.Combine(Application.StartupPath, "TaiKhoan.xml");
                string pathXSLT = Path.Combine(Application.StartupPath, "TaiKhoan.xslt");
                string pathHTML = Path.Combine(Application.StartupPath, "TaiKhoan.html");

                // Tạo đối tượng XslCompiledTransform
                XslCompiledTransform xslt = new XslCompiledTransform();

                // Tải file XSLT
                xslt.Load(pathXSLT);

                // Tạo đối tượng XmlReader để đọc dữ liệu XML
                XmlReader xmlReader = XmlReader.Create(pathXML);

                // Tạo đối tượng XmlWriter để ghi ra HTML
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                XmlWriter writer = XmlWriter.Create(pathHTML, settings);

                // Thực hiện chuyển đổi XML sang HTML bằng XSLT
                xslt.Transform(xmlReader, writer);

                // Đóng writer
                writer.Close();

                // Mở file HTML trong trình duyệt
                Process.Start(pathHTML);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất dữ liệu: " + ex.Message);
            }
        }






        private void btnxml_Click(object sender, EventArgs e)
        {
            chuyendoi();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra có dòng nào được chọn không
                if (dgvtaikhoan.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow selectedRow = dgvtaikhoan.SelectedRows[0];
                string maTaiKhoan = selectedRow.Cells["MaTaiKhoan"].Value?.ToString();
                string tenDangNhap = selectedRow.Cells["TenDangNhap"].Value?.ToString();

                if (string.IsNullOrEmpty(maTaiKhoan))
                {
                    MessageBox.Show("Không thể xác định tài khoản cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa tài khoản '{tenDangNhap}' (Mã: {maTaiKhoan})?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Xóa từ database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                        
                        int rowsAffected = deleteCmd.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã xóa tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataFromDatabase(); // Refresh DataGridView
                            
                            // Clear form
                            txtendangnhap.Clear();
                            txtmatkhau.Clear();
                            cmbvaitro.SelectedIndex = -1;
                            currentMaTaiKhoan = null;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đã chọn tài khoản để sửa chưa
                if (string.IsNullOrEmpty(currentMaTaiKhoan))
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần sửa từ bảng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin từ các điều khiển
                string tenDangNhap = txtendangnhap.Text.Trim();
                string matKhau = txtmatkhau.Text.Trim();

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(tenDangNhap))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbvaitro.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maVaiTro = cmbvaitro.SelectedValue.ToString();

                // Kiểm tra tên đăng nhập đã tồn tại ở tài khoản khác chưa
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra tên đăng nhập trùng (trừ tài khoản hiện tại)
                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MaTaiKhoan != @MaTaiKhoan";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        checkCmd.Parameters.AddWithValue("@MaTaiKhoan", currentMaTaiKhoan);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Cập nhật thông tin tài khoản
                    string updateQuery = "UPDATE TaiKhoan SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, MaVaiTro = @MaVaiTro WHERE MaTaiKhoan = @MaTaiKhoan";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@MaTaiKhoan", currentMaTaiKhoan);
                        updateCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        updateCmd.Parameters.AddWithValue("@MatKhau", matKhau);
                        updateCmd.Parameters.AddWithValue("@MaVaiTro", maVaiTro);

                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã cập nhật tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView
                            LoadDataFromDatabase();

                            // Clear form
                            txtendangnhap.Clear();
                            txtmatkhau.Clear();
                            cmbvaitro.SelectedIndex = -1;
                            currentMaTaiKhoan = null;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
