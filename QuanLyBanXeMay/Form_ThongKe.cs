using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
        }

        private void Form_ThongKe_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Doanh thu");
            comboBox1.Items.Add("Sản phẩm bán chạy");
            comboBox1.Items.Add("Lịch làm việc nhân viên");
            comboBox1.SelectedIndex = 0; // Mặc định chọn mục đầu tiên
        }

        private void xembaocao_Click(object sender, EventArgs e)
        {
            string loaiBaoCao = comboBox1.SelectedItem.ToString();
            string fromDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string toDate = dateTimePicker2.Value.ToString("yyyy-MM-dd");

            switch (loaiBaoCao)
            {
                case "Doanh thu":
                    LoadDoanhThu(fromDate, toDate);
                    break;

                case "Xe bán chạy":
                    LoadSanPhamBanChay(fromDate, toDate);
                    break;

                case "Lịch làm việc nhân viên":
                    LoadLichLamViecNhanVien(fromDate, toDate);
                    break;

                default:
                    MessageBox.Show("Vui lòng chọn loại báo cáo hợp lệ.");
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
            new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = DateTime.Parse(fromDate) },
            new SqlParameter("@toDate", SqlDbType.DateTime) { Value = DateTime.Parse(toDate) }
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
            new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = DateTime.Parse(fromDate) },
            new SqlParameter("@toDate", SqlDbType.DateTime) { Value = DateTime.Parse(toDate) }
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
            SqlParameter[] parameters = {
            new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = DateTime.Parse(fromDate) },
            new SqlParameter("@toDate", SqlDbType.DateTime) { Value = DateTime.Parse(toDate) }
            };

            LoadDataToGrid(query, parameters);
        }


        // Hàm chung để nạp dữ liệu vào DataGridView
        private void LoadDataToGrid(string query, SqlParameter[] parameters)
        {
            // Dùng connection string từ App.config
            string connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Persist Security Info=True;User ID=sa;Password=12345;TrustServerCertificate=True";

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
            DataTable dt = (DataTable)dataGridView1.DataSource;
            if (dt != null)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "XML files (*.xml)|*.xml";
                saveFileDialog.Title = "Lưu báo cáo";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        dt.WriteXml(saveFileDialog.FileName, XmlWriteMode.WriteSchema);
                        MessageBox.Show($"Dữ liệu đã được xuất ra file {saveFileDialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất file: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
            }
        }

        private void Form_ThongKe_Load_1(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Doanh thu");
            comboBox1.Items.Add("Xe bán chạy");
            comboBox1.Items.Add("Lịch làm việc nhân viên");
            comboBox1.SelectedIndex = 0;
        }
    }
}
