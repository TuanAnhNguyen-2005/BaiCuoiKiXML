using System;

using System.Data;

using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Xml.Xsl;
using System.Xml;
namespace QuanLyBanXeMay
{
    public partial class Form_Lichlamviec : Form
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        // Dùng cùng thông tin với App.config
        private string connectionString;

        public Form_Lichlamviec()
        {
            InitializeComponent();
            connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Persist Security Info=True;User ID=sa;Password=12345;TrustServerCertificate=True";
        }
        private void LoadTenNhanViens()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Truy vấn lấy danh sách vai trò
                    string query = "SELECT HoTen FROM NhanVien";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        cobnhanvien.Items.Clear(); // Xóa các mục cũ trong ComboBox
                        while (reader.Read())
                        {
                            cobnhanvien.Items.Add(reader["HoTen"].ToString());
                        }
                    }
                }

                // Chọn vai trò đầu tiên nếu danh sách không rỗng
                if (cobnhanvien.Items.Count > 0)
                {
                    cobnhanvien.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tên nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void datagvlichlamviec_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào một hàng
            if (e.RowIndex >= 0)
            {
                // Lấy dữ liệu từ dòng được chọn trong DataGridView
                DataGridViewRow row = datagvlichlamviec.Rows[e.RowIndex];

                // Gán giá trị từ dòng vào các điều khiển (TextBox, MaskedTextBox, DateTimePicker)
                txtMaNhanVien.Text = row.Cells["MaNhanVien"].Value.ToString();  // Gán mã nhân viên vào TextBox

                // Kiểm tra và gán giá trị ngày làm việc vào DateTimePicker
                if (row.Cells["NgayLamViec"].Value != DBNull.Value)
                {
                    DateTime ngayLamViec = Convert.ToDateTime(row.Cells["NgayLamViec"].Value);
                    dtpNgayLamViec.Value = ngayLamViec;  // Gán giá trị ngày vào DateTimePicker
                }

                // Gán giờ bắt đầu và giờ kết thúc vào MaskedTextBox
                maskedTextBoxGioBatDau.Text = row.Cells["GioBatDau"].Value.ToString();  // Gán giờ bắt đầu vào MaskedTextBox
                maskedTextBoxGioKetThuc.Text = row.Cells["GioKetThuc"].Value.ToString();  // Gán giờ kết thúc vào MaskedTextBox
            }
        }



        private void Form_Lichlamviec_Load(object sender, EventArgs e)
        {
            LoadDataFromDatabase();
            LoadTenNhanViens();
            
            // Đăng ký sự kiện CellClick để xử lý khi người dùng click vào một hàng
            datagvlichlamviec.CellClick += datagvlichlamviec_CellClick;
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MaNhanVien, NgayLamViec, GioBatDau, GioKetThuc FROM LichLamViec ORDER BY MaNhanVien, NgayLamViec";
                    
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        datagvlichlamviec.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu từ database: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy giá trị cần xóa từ control
                string maNhanVien = txtMaNhanVien.Text.Trim();
                DateTime ngayLamViec = dtpNgayLamViec.Value.Date;

                if (string.IsNullOrEmpty(maNhanVien))
                {
                    MessageBox.Show("Vui lòng chọn lịch làm việc cần xóa từ bảng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa lịch làm việc của nhân viên {maNhanVien} vào ngày {ngayLamViec:dd/MM/yyyy}?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Xóa từ database (dùng composite key: MaNhanVien + NgayLamViec)
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM LichLamViec WHERE MaNhanVien = @MaNhanVien AND NgayLamViec = @NgayLamViec";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        deleteCmd.Parameters.AddWithValue("@NgayLamViec", ngayLamViec);
                        
                        int rowsAffected = deleteCmd.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đã xóa lịch làm việc thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataFromDatabase(); // Refresh DataGridView
                            
                            // Clear form
                            txtMaNhanVien.Clear();
                            maskedTextBoxGioBatDau.Clear();
                            maskedTextBoxGioKetThuc.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy lịch làm việc để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy giá trị từ các control
                string maNhanVien = txtMaNhanVien.Text.Trim(); // Mã nhân viên từ TextBox
                DateTime ngayLamViec = dtpNgayLamViec.Value.Date; // Ngày làm việc từ DateTimePicker (chỉ lấy phần ngày)
                string gioBatDau = maskedTextBoxGioBatDau.Text; // Giờ bắt đầu từ MaskedTextBox
                string gioKetThuc = maskedTextBoxGioKetThuc.Text; // Giờ kết thúc từ MaskedTextBox

                // Kiểm tra nhập liệu
                if (string.IsNullOrEmpty(maNhanVien))
                {
                    MessageBox.Show("Vui lòng nhập mã nhân viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TimeSpan.TryParse(gioBatDau, out TimeSpan startTime) ||
                    !TimeSpan.TryParse(gioKetThuc, out TimeSpan endTime))
                {
                    MessageBox.Show("Giờ làm việc không hợp lệ. Vui lòng nhập đúng định dạng HH:mm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (endTime <= startTime)
                {
                    MessageBox.Show("Giờ kết thúc phải sau giờ bắt đầu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trùng lặp trong database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM LichLamViec WHERE MaNhanVien = @MaNhanVien AND NgayLamViec = @NgayLamViec";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        checkCmd.Parameters.AddWithValue("@NgayLamViec", ngayLamViec);
                        
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Lịch làm việc cho nhân viên này vào ngày này đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Thêm vào database
                    string insertQuery = "INSERT INTO LichLamViec (MaNhanVien, NgayLamViec, GioBatDau, GioKetThuc) VALUES (@MaNhanVien, @NgayLamViec, @GioBatDau, @GioKetThuc)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        insertCmd.Parameters.AddWithValue("@NgayLamViec", ngayLamViec);
                        insertCmd.Parameters.AddWithValue("@GioBatDau", startTime);
                        insertCmd.Parameters.AddWithValue("@GioKetThuc", endTime);
                        
                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã thêm lịch làm việc thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Refresh DataGridView
                LoadDataFromDatabase();
                
                // Clear form
                txtMaNhanVien.Clear();
                maskedTextBoxGioBatDau.Clear();
                maskedTextBoxGioKetThuc.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        // Phương thức chuyendoi() để xuất danh sách lịch làm việc ra HTML
        private void chuyendoi()
        {
            try
            {
                // Tạo file XML từ database trước
                string fileXML = Path.Combine(Application.StartupPath, "LichLamViec.xml");
                TaoXML taoXML = new TaoXML();
                string sql = "SELECT * FROM LichLamViec";
                taoXML.taoXML(sql, "LichLamViec", "LichLamViec.xml");
                
                string pathXML = Path.Combine(Application.StartupPath, "LichLamViec.xml");
                string pathXSLT = Path.Combine(Application.StartupPath, "LichLamViec.xslt");
                string pathHTML = Path.Combine(Application.StartupPath, "LichLamViec.html");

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

        private void btnxuatdanhsach_Click(object sender, EventArgs e)
        {
            chuyendoi();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
