using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyBanXeMay
{
    public partial class Form_ThongKe : Form
    {
        public Form_ThongKe()
        {
            InitializeComponent();
            
            // Thêm background gradient
            this.Paint += Form_ThongKe_Paint;
            
            // Áp dụng phân quyền
            ApplyPermissions();
        }
        
        private void ApplyPermissions()
        {
            // Nhân viên không được xuất báo cáo, chỉ được xem
            if (CurrentUser.IsNhanVien())
            {
                xuatbaocao.Visible = false;
                xuatbaocao.Enabled = false;
            }
            else
            {
                xuatbaocao.Visible = true;
                xuatbaocao.Enabled = true;
            }
        }

        private void Form_ThongKe_Paint(object sender, PaintEventArgs e)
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


        private void xembaocao_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại báo cáo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string loaiBaoCao = comboBox1.SelectedItem.ToString();
            string fromDateStr = fromDate.ToString("yyyy-MM-dd");
            string toDateStr = toDate.ToString("yyyy-MM-dd");

            switch (loaiBaoCao)
            {
                case "Doanh thu":
                    LoadDoanhThu(fromDateStr, toDateStr);
                    break;

                case "Sản phẩm bán chạy":
                case "Xe bán chạy":
                    LoadSanPhamBanChay(fromDateStr, toDateStr);
                    break;

                case "Lịch làm việc nhân viên":
                    LoadLichLamViecNhanVien(fromDateStr, toDateStr);
                    break;

                default:
                    MessageBox.Show("Vui lòng chọn loại báo cáo hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }
        // Hàm nạp dữ liệu Doanh thu
        private void LoadDoanhThu(string fromDate, string toDate)
        {
            string query = @"SELECT hd.MaHoaDon,
                                    hd.NgayTaoHoaDon,
                                    hd.PhuongThucThanhToan,
                                    hd.TongTien
                             FROM HoaDon hd
                             WHERE hd.NgayTaoHoaDon BETWEEN @fromDate AND @toDate
                               AND hd.TrangThai = N'Đã thanh toán'
                             ORDER BY hd.NgayTaoHoaDon";

            // Sử dụng SqlParameter để truyền tham số vào câu lệnh SQL
            SqlParameter[] parameters = {
            new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = DateTime.Parse(fromDate).Date },
            new SqlParameter("@toDate", SqlDbType.DateTime) { Value = DateTime.Parse(toDate).Date.AddDays(1).AddSeconds(-1) }
            };

            LoadDataToGrid(query, parameters);
        }

        // Hàm nạp dữ liệu Sản phẩm bán chạy
        private void LoadSanPhamBanChay(string fromDate, string toDate)
        {
            string query = @"SELECT xm.TenXe,
                                    SUM(ct.SoLuong) AS SoLuongBan,
                                    SUM(ct.ThanhTien) AS DoanhThu
                             FROM ChiTietHoaDon ct
                             JOIN XeMay xm ON ct.MaXe = xm.MaXe
                             JOIN HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
                             WHERE hd.NgayTaoHoaDon BETWEEN @fromDate AND @toDate
                               AND hd.TrangThai = N'Đã thanh toán'
                             GROUP BY xm.TenXe
                             ORDER BY SoLuongBan DESC";

            // Sử dụng SqlParameter để truyền tham số vào câu lệnh SQL
            SqlParameter[] parameters = {
            new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = DateTime.Parse(fromDate).Date },
            new SqlParameter("@toDate", SqlDbType.DateTime) { Value = DateTime.Parse(toDate).Date.AddDays(1).AddSeconds(-1) }
            };

            LoadDataToGrid(query, parameters);
        }


        // Hàm nạp dữ liệu Lịch làm việc nhân viên
        private void LoadLichLamViecNhanVien(string fromDate, string toDate)
        {
            string query = @"SELECT NhanVien.HoTen, LichLamViec.NgayLamViec, LichLamViec.GioBatDau, LichLamViec.GioKetThuc 
                      FROM LichLamViec 
                      JOIN NhanVien ON LichLamViec.MaNhanVien = NhanVien.MaNhanVien 
                      WHERE LichLamViec.NgayLamViec BETWEEN @fromDate AND @toDate 
                      ORDER BY NhanVien.HoTen, LichLamViec.NgayLamViec";

            // Sử dụng SqlParameter để truyền tham số vào câu lệnh SQL
            // NgayLamViec là kiểu DATE trong SQL, nên dùng SqlDbType.Date thay vì DateTime
            SqlParameter[] parameters = {
            new SqlParameter("@fromDate", SqlDbType.Date) { Value = DateTime.Parse(fromDate).Date },
            new SqlParameter("@toDate", SqlDbType.Date) { Value = DateTime.Parse(toDate).Date }
            };

            LoadDataToGrid(query, parameters);
        }


        // Hàm chung để nạp dữ liệu vào DataGridView
        private void LoadDataToGrid(string query, SqlParameter[] parameters)
        {
            // Dùng connection string từ App.config
            string connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Nếu có tham số thì thêm vào câu lệnh SQL
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);  // Thêm các tham số vào câu lệnh SQL
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);  // Điền dữ liệu vào DataTable

                    dataGridView1.DataSource = dt;  // Đưa dữ liệu vào DataGridView
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
                }
            }
        }

        private void xuatbaocao_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dữ liệu trong DataGridView không
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất. Vui lòng xem báo cáo trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy DataTable từ DataSource
            DataTable dt = null;
            
            if (dataGridView1.DataSource is DataTable)
            {
                dt = (DataTable)dataGridView1.DataSource;
            }
            else if (dataGridView1.DataSource is DataView)
            {
                dt = ((DataView)dataGridView1.DataSource).Table;
            }
            else if (dataGridView1.DataSource is BindingSource)
            {
                var bindingSource = (BindingSource)dataGridView1.DataSource;
                if (bindingSource.DataSource is DataTable)
                {
                    dt = (DataTable)bindingSource.DataSource;
                }
            }
            else
            {
                // Nếu không phải DataTable, tạo mới từ DataGridView
                dt = new DataTable("BaoCao");
                
                // Thêm các cột
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Visible && !string.IsNullOrEmpty(col.Name))
                    {
                        Type columnType = col.ValueType ?? typeof(string);
                        dt.Columns.Add(col.Name, columnType);
                    }
                }
                
                // Thêm các dòng dữ liệu
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow && row.Visible)
                    {
                        DataRow newRow = dt.NewRow();
                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            if (col.Visible && !string.IsNullOrEmpty(col.Name))
                            {
                                DataGridViewCell cell = row.Cells[col.Index];
                                if (cell.Value != null && cell.Value != DBNull.Value)
                                {
                                    try
                                    {
                                        newRow[col.Name] = cell.Value;
                                    }
                                    catch
                                    {
                                        string stringValue = cell.Value?.ToString();
                                        newRow[col.Name] = string.IsNullOrEmpty(stringValue) ? DBNull.Value : (object)stringValue;
                                    }
                                }
                                else
                                {
                                    newRow[col.Name] = DBNull.Value;
                                }
                            }
                        }
                        dt.Rows.Add(newRow);
                    }
                }
            }

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
            saveFileDialog.Title = "Lưu báo cáo";
            saveFileDialog.FileName = $"BaoCao_{DateTime.Now:yyyyMMdd_HHmmss}.xml";
            
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dt.WriteXml(saveFileDialog.FileName, XmlWriteMode.WriteSchema);
                    MessageBox.Show($"Dữ liệu đã được xuất ra file:\n{saveFileDialog.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form_ThongKe_Load_1(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Doanh thu");
            comboBox1.Items.Add("Sản phẩm bán chạy");
            comboBox1.Items.Add("Lịch làm việc nhân viên");
            comboBox1.SelectedIndex = 0;
            
            // Thiết lập giá trị mặc định cho dateTimePicker
            dateTimePicker1.Value = DateTime.Now.AddMonths(-1);
            dateTimePicker2.Value = DateTime.Now;
        }
    }
}
