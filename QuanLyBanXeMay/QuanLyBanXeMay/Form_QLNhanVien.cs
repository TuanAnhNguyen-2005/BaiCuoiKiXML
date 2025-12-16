using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Xml.Xsl;
using System.Diagnostics;

namespace QuanLyBanXeMay
{
    public partial class Form_QLNhanVien : Form
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        private string connectionString;
        
        // Biến để lưu mã nhân viên đang được chọn để sửa
        private string currentMaNhanVien = null;

        public Form_QLNhanVien()
        {
            InitializeComponent();
            connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Integrated Security=True;TrustServerCertificate=True";
            
            // Thêm background gradient
            this.Paint += Form_QLNhanVien_Paint;
        }

        private void Form_QLNhanVien_Paint(object sender, PaintEventArgs e)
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

        private void Form_QLNhanVien_Load(object sender, EventArgs e)
        {
            LoadVaiTroComboBox();
            LoadDataFromDatabase();
            
            // Đăng ký sự kiện CellClick để xử lý khi người dùng click vào một hàng
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            
            // Áp dụng phân quyền
            ApplyPermissions();
        }
        
        private void ApplyPermissions()
        {
            // Nhân viên chỉ được xem, không được thêm/sửa/xóa
            if (CurrentUser.IsNhanVien())
            {
                btnThem.Visible = false;
                btnThem.Enabled = false;
                btnSua.Visible = false;
                btnSua.Enabled = false;
                btnXoa.Visible = false;
                btnXoa.Enabled = false;
                
                // Ẩn các textbox input để chỉ xem
                txtHoTen.ReadOnly = true;
                dtpNgayVaoLam.Enabled = false;
                txtSoDienThoai.ReadOnly = true;
                cmbVaiTro.Enabled = false;
                txtTenDangNhap.ReadOnly = true;
                txtMatKhau.ReadOnly = true;
                
                // Chỉ cho phép xem XML
                btnXemXML.Visible = true;
                btnXemXML.Enabled = true;
            }
            else
            {
                // Chủ và quản lý có đầy đủ quyền
                btnThem.Visible = true;
                btnThem.Enabled = true;
                btnSua.Visible = true;
                btnSua.Enabled = true;
                btnXoa.Visible = true;
                btnXoa.Enabled = true;
                
                txtHoTen.ReadOnly = false;
                dtpNgayVaoLam.Enabled = true;
                txtSoDienThoai.ReadOnly = false;
                cmbVaiTro.Enabled = true;
                txtTenDangNhap.ReadOnly = false;
                txtMatKhau.ReadOnly = false;
                
                btnXemXML.Visible = true;
                btnXemXML.Enabled = true;
            }
        }

        private void LoadVaiTroComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT MaVaiTro, TenVaiTro FROM VaiTro ORDER BY TenVaiTro";
                    
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbVaiTro.DisplayMember = "TenVaiTro";
                    cmbVaiTro.ValueMember = "MaVaiTro";
                    cmbVaiTro.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu vào ComboBox: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy thông tin nhân viên kèm vai trò và mật khẩu từ tài khoản (không lấy MaTaiKhoan)
                    string query = @"SELECT nv.MaNhanVien, nv.HoTen, nv.NgayVaoLam, nv.SoDienThoai, 
                                            tk.TenDangNhap, vt.TenVaiTro, tk.MatKhau
                                     FROM NhanVien nv
                                     LEFT JOIN TaiKhoan tk ON nv.MaTaiKhoan = tk.MaTaiKhoan
                                     LEFT JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                                     ORDER BY nv.MaNhanVien";
                    
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvNhanVien.DataSource = dt;
                        
                        // Ẩn cột MaTaiKhoan nếu có (để đảm bảo không hiển thị)
                        if (dgvNhanVien.Columns.Contains("MaTaiKhoan"))
                        {
                            dgvNhanVien.Columns["MaTaiKhoan"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu từ database: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào một hàng hợp lệ
            if (e.RowIndex >= 0)
            {
                // Lấy dữ liệu từ dòng được chọn trong DataGridView
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                // Lưu mã nhân viên hiện tại
                currentMaNhanVien = row.Cells["MaNhanVien"].Value?.ToString();

                // Điền dữ liệu vào các control
                txtMaNhanVien.Text = currentMaNhanVien;
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                
                if (row.Cells["NgayVaoLam"].Value != DBNull.Value)
                {
                    dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
                }
                
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();

                // Điền thông tin tài khoản
                string tenDangNhap = row.Cells["TenDangNhap"].Value?.ToString();
                string matKhau = row.Cells["MatKhau"].Value?.ToString();
                string tenVaiTro = row.Cells["TenVaiTro"].Value?.ToString();

                txtTenDangNhap.Text = tenDangNhap ?? "";
                txtMatKhau.Text = matKhau ?? "";

                // Chọn vai trò trong ComboBox
                if (!string.IsNullOrEmpty(tenVaiTro))
                {
                    for (int i = 0; i < cmbVaiTro.Items.Count; i++)
                    {
                        DataRowView drv = cmbVaiTro.Items[i] as DataRowView;
                        if (drv != null && drv["TenVaiTro"].ToString() == tenVaiTro)
                        {
                            cmbVaiTro.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private string GenerateMaNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MAX(CAST(SUBSTRING(MaNhanVien, 3, LEN(MaNhanVien) - 2) AS INT)) FROM NhanVien WHERE MaNhanVien LIKE 'NV%'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        int nextNumber = (result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
                        return $"NV{nextNumber:D3}";
                    }
                }
            }
            catch
            {
                return "NV001";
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các điều khiển
                string hoTen = txtHoTen.Text.Trim();
                DateTime ngayVaoLam = dtpNgayVaoLam.Value.Date;
                string soDienThoai = txtSoDienThoai.Text.Trim();
                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string maVaiTro = null;

                if (cmbVaiTro.SelectedValue != null && cmbVaiTro.SelectedValue != DBNull.Value)
                {
                    maVaiTro = cmbVaiTro.SelectedValue.ToString();
                }

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(hoTen))
                {
                    MessageBox.Show("Vui lòng nhập họ tên nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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

                if (string.IsNullOrEmpty(maVaiTro))
                {
                    MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Sinh mã nhân viên tự động
                string maNhanVien = GenerateMaNhanVien();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Kiểm tra tên đăng nhập đã tồn tại chưa
                            string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
                            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (count > 0)
                                {
                                    MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    transaction.Rollback();
                                    return;
                                }
                            }

                            // Tạo tài khoản mới
                            string maTaiKhoan = GenerateMaTaiKhoan();
                            string insertTaiKhoanQuery = "INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, MaVaiTro) VALUES (@MaTaiKhoan, @TenDangNhap, @MatKhau, @MaVaiTro)";
                            using (SqlCommand insertTaiKhoanCmd = new SqlCommand(insertTaiKhoanQuery, conn, transaction))
                            {
                                insertTaiKhoanCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                insertTaiKhoanCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                                insertTaiKhoanCmd.Parameters.AddWithValue("@MatKhau", matKhau);
                                insertTaiKhoanCmd.Parameters.AddWithValue("@MaVaiTro", maVaiTro);
                                insertTaiKhoanCmd.ExecuteNonQuery();
                            }

                            // Thêm nhân viên và gán tài khoản
                            string insertNhanVienQuery = "INSERT INTO NhanVien (MaNhanVien, HoTen, NgayVaoLam, SoDienThoai, MaTaiKhoan) VALUES (@MaNhanVien, @HoTen, @NgayVaoLam, @SoDienThoai, @MaTaiKhoan)";
                            using (SqlCommand insertNhanVienCmd = new SqlCommand(insertNhanVienQuery, conn, transaction))
                            {
                                insertNhanVienCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                                insertNhanVienCmd.Parameters.AddWithValue("@HoTen", hoTen);
                                insertNhanVienCmd.Parameters.AddWithValue("@NgayVaoLam", ngayVaoLam);
                                insertNhanVienCmd.Parameters.AddWithValue("@SoDienThoai", string.IsNullOrEmpty(soDienThoai) ? (object)DBNull.Value : soDienThoai);
                                insertNhanVienCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                insertNhanVienCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Thêm nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Refresh DataGridView
                LoadDataFromDatabase();
                
                // Clear form
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đã chọn nhân viên để sửa chưa
                if (string.IsNullOrEmpty(currentMaNhanVien))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa từ bảng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin từ các điều khiển
                string hoTen = txtHoTen.Text.Trim();
                DateTime ngayVaoLam = dtpNgayVaoLam.Value.Date;
                string soDienThoai = txtSoDienThoai.Text.Trim();
                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string maVaiTro = null;

                if (cmbVaiTro.SelectedValue != null && cmbVaiTro.SelectedValue != DBNull.Value)
                {
                    maVaiTro = cmbVaiTro.SelectedValue.ToString();
                }

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(hoTen))
                {
                    MessageBox.Show("Vui lòng nhập họ tên nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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

                if (string.IsNullOrEmpty(maVaiTro))
                {
                    MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Lấy mã tài khoản hiện tại của nhân viên
                            string getMaTaiKhoanQuery = "SELECT MaTaiKhoan FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
                            string maTaiKhoan = null;
                            using (SqlCommand getCmd = new SqlCommand(getMaTaiKhoanQuery, conn, transaction))
                            {
                                getCmd.Parameters.AddWithValue("@MaNhanVien", currentMaNhanVien);
                                object result = getCmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    maTaiKhoan = result.ToString();
                                }
                            }

                            if (string.IsNullOrEmpty(maTaiKhoan))
                            {
                                // Nếu chưa có tài khoản, tạo mới
                                maTaiKhoan = GenerateMaTaiKhoan();
                                
                                // Kiểm tra tên đăng nhập đã tồn tại chưa
                                string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
                                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                                {
                                    checkCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                    if (count > 0)
                                    {
                                        MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        transaction.Rollback();
                                        return;
                                    }
                                }

                                // Tạo tài khoản mới
                                string insertTaiKhoanQuery = "INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, MaVaiTro) VALUES (@MaTaiKhoan, @TenDangNhap, @MatKhau, @MaVaiTro)";
                                using (SqlCommand insertCmd = new SqlCommand(insertTaiKhoanQuery, conn, transaction))
                                {
                                    insertCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                    insertCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                                    insertCmd.Parameters.AddWithValue("@MatKhau", matKhau);
                                    insertCmd.Parameters.AddWithValue("@MaVaiTro", maVaiTro);
                                    insertCmd.ExecuteNonQuery();
                                }

                                // Cập nhật nhân viên với tài khoản mới
                                string updateNhanVienQuery = "UPDATE NhanVien SET HoTen = @HoTen, NgayVaoLam = @NgayVaoLam, SoDienThoai = @SoDienThoai, MaTaiKhoan = @MaTaiKhoan WHERE MaNhanVien = @MaNhanVien";
                                using (SqlCommand updateCmd = new SqlCommand(updateNhanVienQuery, conn, transaction))
                                {
                                    updateCmd.Parameters.AddWithValue("@MaNhanVien", currentMaNhanVien);
                                    updateCmd.Parameters.AddWithValue("@HoTen", hoTen);
                                    updateCmd.Parameters.AddWithValue("@NgayVaoLam", ngayVaoLam);
                                    updateCmd.Parameters.AddWithValue("@SoDienThoai", string.IsNullOrEmpty(soDienThoai) ? (object)DBNull.Value : soDienThoai);
                                    updateCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                    updateCmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Nếu đã có tài khoản, kiểm tra tên đăng nhập có thay đổi không
                                string getTenDangNhapQuery = "SELECT TenDangNhap FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
                                string tenDangNhapCu = null;
                                using (SqlCommand getCmd = new SqlCommand(getTenDangNhapQuery, conn, transaction))
                                {
                                    getCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                    object result = getCmd.ExecuteScalar();
                                    if (result != null)
                                    {
                                        tenDangNhapCu = result.ToString();
                                    }
                                }

                                // Nếu tên đăng nhập thay đổi, kiểm tra trùng
                                if (tenDangNhap != tenDangNhapCu)
                                {
                                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MaTaiKhoan != @MaTaiKhoan";
                                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                                    {
                                        checkCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                                        checkCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                        if (count > 0)
                                        {
                                            MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            transaction.Rollback();
                                            return;
                                        }
                                    }
                                }

                                // Cập nhật tài khoản
                                string updateTaiKhoanQuery = "UPDATE TaiKhoan SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, MaVaiTro = @MaVaiTro WHERE MaTaiKhoan = @MaTaiKhoan";
                                using (SqlCommand updateCmd = new SqlCommand(updateTaiKhoanQuery, conn, transaction))
                                {
                                    updateCmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                                    updateCmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                                    updateCmd.Parameters.AddWithValue("@MatKhau", matKhau);
                                    updateCmd.Parameters.AddWithValue("@MaVaiTro", maVaiTro);
                                    updateCmd.ExecuteNonQuery();
                                }

                                // Cập nhật nhân viên
                                string updateNhanVienQuery = "UPDATE NhanVien SET HoTen = @HoTen, NgayVaoLam = @NgayVaoLam, SoDienThoai = @SoDienThoai WHERE MaNhanVien = @MaNhanVien";
                                using (SqlCommand updateCmd = new SqlCommand(updateNhanVienQuery, conn, transaction))
                                {
                                    updateCmd.Parameters.AddWithValue("@MaNhanVien", currentMaNhanVien);
                                    updateCmd.Parameters.AddWithValue("@HoTen", hoTen);
                                    updateCmd.Parameters.AddWithValue("@NgayVaoLam", ngayVaoLam);
                                    updateCmd.Parameters.AddWithValue("@SoDienThoai", string.IsNullOrEmpty(soDienThoai) ? (object)DBNull.Value : soDienThoai);
                                    updateCmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Đã cập nhật nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView
                            LoadDataFromDatabase();

                            // Clear form
                            ClearForm();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra có dòng nào được chọn không
                if (dgvNhanVien.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow selectedRow = dgvNhanVien.SelectedRows[0];
                string maNhanVien = selectedRow.Cells["MaNhanVien"].Value?.ToString();
                string hoTen = selectedRow.Cells["HoTen"].Value?.ToString();

                if (string.IsNullOrEmpty(maNhanVien))
                {
                    MessageBox.Show("Không thể xác định nhân viên cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra nhân viên có liên quan đến dữ liệu khác không
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Kiểm tra có hóa đơn nào của nhân viên này không
                    string checkHoaDonQuery = "SELECT COUNT(*) FROM HoaDon WHERE MaNhanVien = @MaNhanVien";
                    using (SqlCommand checkCmd = new SqlCommand(checkHoaDonQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Không thể xóa nhân viên này vì đã có hóa đơn liên quan.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Kiểm tra có lịch làm việc nào của nhân viên này không
                    string checkLichLamViecQuery = "SELECT COUNT(*) FROM LichLamViec WHERE MaNhanVien = @MaNhanVien";
                    using (SqlCommand checkCmd = new SqlCommand(checkLichLamViecQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Không thể xóa nhân viên này vì đã có lịch làm việc liên quan.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa nhân viên '{hoTen}' (Mã: {maNhanVien})?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Xóa từ database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        
                        int rowsAffected = deleteCmd.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã xóa nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataFromDatabase(); // Refresh DataGridView
                            
                            // Clear form
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            dtpNgayVaoLam.Value = DateTime.Now;
            txtSoDienThoai.Clear();
            cmbVaiTro.SelectedIndex = -1;
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            currentMaNhanVien = null;
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        // Phương thức chuyendoi() để xuất danh sách tài khoản ra HTML
        private void XuatXMLTaiKhoan()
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

                // Kiểm tra file XSLT có tồn tại không
                if (!File.Exists(pathXSLT))
                {
                    MessageBox.Show("Không tìm thấy file TaiKhoan.xslt. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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
                MessageBox.Show("Lỗi khi xuất dữ liệu XML: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemXML_Click(object sender, EventArgs e)
        {
            XuatXMLTaiKhoan();
        }
    }
}

