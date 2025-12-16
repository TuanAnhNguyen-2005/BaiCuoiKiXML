using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanXeMay
{
    public partial class Form_QLBan : Form
    {
        // Dùng connection string từ App.config (MotoStoreDb)
        private string connectionString;
        private readonly Dictionary<string, int> slotInvoices = new Dictionary<string, int>();
        public Form_QLBan()
        {
            InitializeComponent();
            connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Integrated Security=True;TrustServerCertificate=True";
        }

        // Hàm LoadRoles để tải danh mục vào ComboBox
        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Truy vấn SQL để lấy danh mục xe
                    string query = "SELECT MaDanhMuc, TenDanhMuc FROM DanhMucXe";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dtDanhMuc = new DataTable();
                    adapter.Fill(dtDanhMuc);

                    // Đổ dữ liệu vào ComboBox 1 (Danh mục)
                    comboBoxdanhmuc.DataSource = dtDanhMuc;
                    comboBoxdanhmuc.DisplayMember = "TenDanhMuc"; // Hiển thị tên danh mục
                    comboBoxdanhmuc.ValueMember = "MaDanhMuc";   // Giá trị là mã danh mục
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex.ToString());
            }
        }

        private void LoadSanPhamTheoDanhMuc(string maDanhMuc)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Truy vấn SQL để lấy xe theo mã danh mục
                    string query = "SELECT MaXe, TenXe, Gia FROM XeMay WHERE MaDanhMuc = @MaDanhMuc";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dtSanPham = new DataTable();
                    adapter.Fill(dtSanPham);

                    // Đổ dữ liệu vào ComboBox 2 (Sản phẩm)
                    comboBoxsanpham.DataSource = dtSanPham;
                    comboBoxsanpham.DisplayMember = "TenXe"; // Hiển thị tên xe
                    comboBoxsanpham.ValueMember = "MaXe";   // Giá trị là mã xe
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex.ToString());
            }
        }


        private void Form_QLBan_Load_1(object sender, EventArgs e)
        {
            LoadDanhMuc();
            if (comboBoxdanhmuc.SelectedValue != null)
            {
                LoadSanPham(comboBoxdanhmuc.SelectedValue.ToString());
            }

            ban1.Click += Button_Click;
            ban2.Click += Button_Click;
            ban3.Click += Button_Click;
            ban4.Click += Button_Click;
            ban5.Click += Button_Click;
            ban6.Click += Button_Click;

            soban.Text = "Đơn 1";
            
            // Thêm background gradient
            this.Paint += Form_QLBan_Paint;
        }

        private void Form_QLBan_Paint(object sender, PaintEventArgs e)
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
        private void button7_Click(object sender, EventArgs e)
        {
            string slotName = soban.Text;
            string maXe = comboBoxsanpham.SelectedValue?.ToString();
            int soLuong = (int)soluong.Value;

            if (string.IsNullOrEmpty(maXe))
            {
                MessageBox.Show("Vui lòng chọn xe cần bán");
                return;
            }

            int maHoaDon;
            try
            {
                maHoaDon = EnsureInvoiceForSlot(slotName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Gọi stored procedure để thêm chi tiết hóa đơn
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("AddChiTietHoaDon", conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    // Thêm tham số cho stored procedure
                    cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                    cmd.Parameters.AddWithValue("@MaXe", maXe);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);

                    // Thực thi stored procedure
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đã thêm xe vào đơn hàng!");

                    // Cập nhật giao diện (nếu cần thiết)
                    LoadInvoiceDetails(slotName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }

            LoadInvoiceDetails(slotName);
            TinhTongTien();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxsanpham_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBoxdanhmuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxdanhmuc.SelectedValue != null)
            {
                string maDanhMuc = this.comboBoxdanhmuc.SelectedValue.ToString(); // Lấy mã danh mục
                LoadSanPham(maDanhMuc); // Gọi hàm để tải sản phẩm thuộc danh mục
            }
        }

        private void LoadSanPham(string maDanhMuc)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Truy vấn SQL để lấy xe theo mã danh mục
                    string query = "SELECT MaXe, TenXe, Gia FROM XeMay WHERE MaDanhMuc = @MaDanhMuc";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dtSanPham = new DataTable();
                    adapter.Fill(dtSanPham);

                    // Đổ dữ liệu vào ComboBox 2 (Sản phẩm)
                    comboBoxsanpham.DataSource = dtSanPham;
                    comboBoxsanpham.DisplayMember = "TenXe"; // Hiển thị tên xe
                    comboBoxsanpham.ValueMember = "MaXe";   // Giá trị là mã xe
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex.ToString());
            }
        }


        private void ban1_Click(object sender, EventArgs e)
        {

        }

        private int EnsureInvoiceForSlot(string slotName, string maKhachHang = null)
        {
            if (slotInvoices.TryGetValue(slotName, out int currentId))
            {
                return currentId;
            }

            // Lấy MaNhanVien từ CurrentUser
            string maNhanVien = CurrentUser.MaNhanVien;
            if (string.IsNullOrEmpty(maNhanVien))
            {
                throw new Exception("Không tìm thấy thông tin nhân viên. Vui lòng đăng nhập lại.");
            }

            // Nếu không có MaKhachHang, sử dụng khách hàng mặc định (KH000)
            if (string.IsNullOrEmpty(maKhachHang))
            {
                // Sử dụng khách hàng mặc định KH000 (đã được tạo trong SQL)
                maKhachHang = "KH000";
                
                // Kiểm tra xem khách hàng mặc định có tồn tại không, nếu không thì tạo mới
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM KhachHang WHERE MaKhachHang = @MaKhachHang";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            // Tạo khách hàng mặc định nếu chưa có
                            string insertKhachHang = "INSERT INTO KhachHang (MaKhachHang, HoTen, SoDienThoai, DiaChi) VALUES (@MaKhachHang, N'Khách hàng mặc định', NULL, NULL)";
                            using (SqlCommand insertCmd = new SqlCommand(insertKhachHang, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Tạo hóa đơn với đầy đủ thông tin: MaNhanVien và MaKhachHang (cả hai đều NOT NULL trong SQL)
                string insertQuery = "INSERT INTO HoaDon (NgayTaoHoaDon, MaNhanVien, MaKhachHang) OUTPUT INSERTED.MaHoaDon VALUES (GETDATE(), @MaNhanVien, @MaKhachHang)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    cmd.Parameters.AddWithValue("@MaKhachHang", maKhachHang);

                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    slotInvoices[slotName] = newId;
                    return newId;
                }
            }
        }
        private void Button_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button; // Lấy button mà người dùng đã nhấn

            if (clickedButton != null)
            {
                soban.Text = clickedButton.Text;
                LoadInvoiceDetails(clickedButton.Text);
                TinhTongTien();
            }
        }
        private void LoadInvoiceDetails(string slotName)
        {
            try
            {
                if (!slotInvoices.TryGetValue(slotName, out int maHoaDon))
                {
                    chitietdondataGridView.DataSource = null;
                    textBoxtongtien.Clear();
                    textBoxthanhtien.Clear();
                    return;
                }
                // Kết nối đến cơ sở dữ liệu
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Câu lệnh SQL để lấy chi tiết hóa đơn của bàn theo tên bàn
                    // Dùng DonGia và ThanhTien từ ChiTietHoaDon (đã được tính sẵn trong stored procedure)
                    string query = @"
                        SELECT
                            cthd.MaHoaDon,
                            cthd.MaXe,
                            xm.TenXe,
                            xm.Gia,
                            cthd.SoLuong,
                            (cthd.SoLuong * xm.Gia) AS ThanhTien
                        FROM ChiTietHoaDon cthd
                        INNER JOIN XeMay xm ON cthd.MaXe = xm.MaXe
                        WHERE cthd.MaHoaDon = @MaHoaDon";


                    // Tạo command để thực thi câu lệnh SQL
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);

                        // Đọc dữ liệu từ cơ sở dữ liệu
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();

                        // Đổ dữ liệu vào DataTable
                        dataAdapter.Fill(dataTable);

                        // Cập nhật GridView với dữ liệu hóa đơn chi tiết
                        chitietdondataGridView.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhTongTien()
        {
            try
            {
                int tongTien = 0;

                // Lặp qua các hàng trong DataGridView để tính tổng cột ThanhTien
                foreach (DataGridViewRow row in chitietdondataGridView.Rows)
                {
                    // Kiểm tra nếu cột ThanhTien có giá trị hợp lệ
                    if (row.Cells["ThanhTien"].Value != DBNull.Value)
                    {
                        tongTien += Convert.ToInt32(row.Cells["ThanhTien"].Value);
                    }
                }

                // Hiển thị tổng số tiền lên TextBox
                textBoxtongtien.Text = tongTien.ToString(); // Chỉ hiển thị giá trị tổng tiền dưới dạng số nguyên

                // Kiểm tra và trừ giá trị giảm giá
                int giamGia = 0;
                if (!string.IsNullOrEmpty(textBoxgiamgia.Text))
                {
                    giamGia = Convert.ToInt32(textBoxgiamgia.Text); // Lấy giá trị giảm giá từ TextBox
                }

                // Tính toán lại thành tiền sau khi trừ giảm giá
                int thanhtien = tongTien - giamGia;
                textBoxthanhtien.Text = thanhtien.ToString(); // Hiển thị thành tiền sau khi trừ giảm giá
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính tổng tiền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void buttonthanhtoan_Click_1(object sender, EventArgs e)
        {
            string slotName = soban.Text;
            if (!slotInvoices.TryGetValue(slotName, out int maHoaDon))
            {
                MessageBox.Show("Chưa có đơn hàng để thanh toán.");
                return;
            }

            // Dùng stored procedure ThanhToanHoaDon để thanh toán
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand("ThanhToanHoaDon", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        command.Parameters.AddWithValue("@PhuongThucThanhToan", "Tiền mặt");

                        command.ExecuteNonQuery();

                        MessageBox.Show("Đã thanh toán thành công!");
                        slotInvoices.Remove(slotName);
                        chitietdondataGridView.DataSource = null;
                        textBoxtongtien.Clear();
                        textBoxthanhtien.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
