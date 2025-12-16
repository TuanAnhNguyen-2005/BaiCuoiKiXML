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
using System.Xml;
using System.Xml.Xsl;

namespace QuanLyBanXeMay
{
    public partial class Form_QLSanpham : Form
    {
        // Dùng cùng thông tin với App.config
        private string connectionString;
        public Form_QLSanpham()
        {
            InitializeComponent();
            connectionString = DbConfig.GetConnectionString("MotoStoreDb")
                ?? "Data Source=DESKTOP-HRB1243;Initial Catalog=QuanLyBanXeMay;Integrated Security=True;TrustServerCertificate=True";
        }

        private void Form_QLSanpham_Load(object sender, EventArgs e)
        {
            // Thêm background gradient
            this.Paint += Form_QLSanpham_Paint;
        }

        private void Form_QLSanpham_Paint(object sender, PaintEventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {


                // Kết nối cơ sở dữ liệu
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lệnh SQL để lấy dữ liệu bảng XeMay
                    string query = "SELECT * FROM XeMay";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        // Tạo DataTable và điền dữ liệu
                        DataTable table = new DataTable("SanPham");
                        adapter.Fill(table);

                        // Chuyển DataTable thành XML
                        using (StringWriter stringWriter = new StringWriter())
                        {
                            table.WriteXml(stringWriter, XmlWriteMode.WriteSchema);

                            // Lưu XML vào file
                            string filePath = Application.StartupPath + "\\SanPham.xml";
                            File.WriteAllText(filePath, stringWriter.ToString());

                            // Thông báo hoàn thành
                            MessageBox.Show($"File XML đã được lưu tại: {filePath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Đường dẫn đến tệp XML đã tạo từ Button1
                string xmlFilePath = Path.Combine(Application.StartupPath, "SanPham.xml");

                // Kiểm tra xem tệp XML có tồn tại không
                if (!File.Exists(xmlFilePath))
                {
                    MessageBox.Show("File XML không tồn tại. Vui lòng xuất XML danh sách xe trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                    // Đường dẫn đến tệp HTML để lưu
                string htmlFilePath = Path.Combine(Application.StartupPath, "SanPham.html");

                    // Tạo HTML từ XML
                    DataSet dataSet = new DataSet();
                    dataSet.ReadXml(xmlFilePath);

                if (dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("File XML không có dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                    StringBuilder htmlBuilder = new StringBuilder();

                htmlBuilder.AppendLine("<!DOCTYPE html>");
                    htmlBuilder.AppendLine("<html>");
                htmlBuilder.AppendLine("<head>");
                htmlBuilder.AppendLine("<meta charset='UTF-8'>");
                htmlBuilder.AppendLine("<title>Danh sách sản phẩm</title>");
                htmlBuilder.AppendLine("<style>");
                htmlBuilder.AppendLine("table { border-collapse: collapse; width: 100%; margin: 20px 0; }");
                htmlBuilder.AppendLine("th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }");
                htmlBuilder.AppendLine("th { background-color: #4CAF50; color: white; }");
                htmlBuilder.AppendLine("tr:nth-child(even) { background-color: #f2f2f2; }");
                htmlBuilder.AppendLine("h1 { color: #333; }");
                htmlBuilder.AppendLine("</style>");
                htmlBuilder.AppendLine("</head>");
                    htmlBuilder.AppendLine("<body>");
                    htmlBuilder.AppendLine("<h1>Danh sách sản phẩm</h1>");
                htmlBuilder.AppendLine("<table>");

                    // Thêm tiêu đề bảng
                    htmlBuilder.AppendLine("<tr>");
                    foreach (DataColumn column in dataSet.Tables[0].Columns)
                    {
                    htmlBuilder.AppendLine($"<th>{System.Security.SecurityElement.Escape(column.ColumnName)}</th>");
                    }
                    htmlBuilder.AppendLine("</tr>");

                    // Thêm dữ liệu
                    foreach (DataRow row in dataSet.Tables[0].Rows)
                    {
                        htmlBuilder.AppendLine("<tr>");
                        foreach (var item in row.ItemArray)
                        {
                        string value = item?.ToString() ?? "";
                        htmlBuilder.AppendLine($"<td>{System.Security.SecurityElement.Escape(value)}</td>");
                        }
                        htmlBuilder.AppendLine("</tr>");
                    }

                    htmlBuilder.AppendLine("</table>");
                    htmlBuilder.AppendLine("</body>");
                    htmlBuilder.AppendLine("</html>");

                    // Lưu file HTML
                File.WriteAllText(htmlFilePath, htmlBuilder.ToString(), Encoding.UTF8);

                    // Mở file HTML trong trình duyệt mặc định
                    System.Diagnostics.Process.Start(htmlFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM HoaDon"; // Lấy toàn bộ hóa đơn
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable("HoaDon");
                    adapter.Fill(table);
                    string filePath = Path.Combine(Application.StartupPath, "HoaDon.xml");
                    table.WriteXml(filePath, XmlWriteMode.WriteSchema);

                    MessageBox.Show($"Tệp XML đã được lưu tại: {filePath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo tệp XML từ cơ sở dữ liệu
                TaoXML taoXML = new TaoXML();
                string sql = "SELECT * FROM HoaDon"; // Câu truy vấn lấy toàn bộ hóa đơn
                string fileXML = "HoaDon.xml"; // Tên file XML
                taoXML.taoXML(sql, "HoaDon", fileXML);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                // Đường dẫn đến các tệp XML, XSLT và HTML
                string xmlPath = Path.Combine(Application.StartupPath, "HoaDon.xml");
                string xsltPath = Path.Combine(Application.StartupPath, "HoaDon.xslt");
                string htmlPath = Path.Combine(Application.StartupPath, "HoaDon.html");

                // Kiểm tra xem các tệp XML và XSLT có tồn tại không
                if (!File.Exists(xmlPath))
                {
                    MessageBox.Show($"Tệp XML không tồn tại tại: {xmlPath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!File.Exists(xsltPath))
                {
                    MessageBox.Show($"Tệp XSLT không tồn tại tại: {xsltPath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Khởi tạo đối tượng XSLT để thực hiện chuyển đổi
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xsltPath);  // Tải tệp XSLT

                // Thực hiện chuyển đổi XML sang HTML
                using (StreamWriter writer = new StreamWriter(htmlPath))
                {
                    xslt.Transform(xmlPath, null, writer);  // Không cần truyền tham số thêm nếu không có
                }

                // Mở tệp HTML trong trình duyệt mặc định
                System.Diagnostics.Process.Start(htmlPath);
            }
            catch (Exception ex)
            {
                // Xử lý và thông báo lỗi
                MessageBox.Show($"Lỗi: {ex.Message}\n{ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Lấy mã hóa đơn từ TextBox
            string maHoaDon = textBox1.Text.Trim();

            // Kiểm tra nếu TextBox trống
            if (string.IsNullOrEmpty(maHoaDon))
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn cần tìm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tìm kiếm trực tiếp từ database (ưu tiên) hoặc từ XML
            TimKiemHoaDonTuDatabase(maHoaDon);
        }
        // Tìm kiếm hóa đơn trực tiếp từ database
        private void TimKiemHoaDonTuDatabase(string maHoaDon)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Query để lấy thông tin hóa đơn và chi tiết
                    string query = @"SELECT hd.MaHoaDon, hd.NgayTaoHoaDon, hd.MaKhachHang, kh.HoTen AS TenKhachHang,
                                            hd.MaNhanVien, nv.HoTen AS TenNhanVien,
                                            hd.PhuongThucThanhToan, hd.TongTien, hd.TrangThai
                                     FROM HoaDon hd
                                     LEFT JOIN KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                                     LEFT JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                                     WHERE hd.MaHoaDon = @MaHoaDon";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Kiểm tra nếu maHoaDon là số
                        int maHoaDonInt;
                        if (int.TryParse(maHoaDon, out maHoaDonInt))
                        {
                            cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDonInt);
                        }
                        else
                        {
                            MessageBox.Show("Mã hóa đơn không hợp lệ. Vui lòng nhập số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Tạo HTML với thông tin chi tiết
                                StringBuilder htmlContent = new StringBuilder();
                                
                                htmlContent.AppendLine("<!DOCTYPE html>");
                                htmlContent.AppendLine("<html><head>");
                                htmlContent.AppendLine("<meta charset='UTF-8'>");
                                htmlContent.AppendLine("<title>Hóa đơn " + System.Security.SecurityElement.Escape(maHoaDon) + "</title>");
                                htmlContent.AppendLine("<style>");
                                htmlContent.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
                                htmlContent.AppendLine("h1 { color: #333; border-bottom: 3px solid #4CAF50; padding-bottom: 10px; }");
                                htmlContent.AppendLine("table { border-collapse: collapse; width: 100%; margin: 20px 0; }");
                                htmlContent.AppendLine("th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }");
                                htmlContent.AppendLine("th { background-color: #4CAF50; color: white; }");
                                htmlContent.AppendLine("tr:nth-child(even) { background-color: #f2f2f2; }");
                                htmlContent.AppendLine(".info-section { margin: 20px 0; }");
                                htmlContent.AppendLine(".info-label { font-weight: bold; color: #555; }");
                                htmlContent.AppendLine("</style>");
                                htmlContent.AppendLine("</head><body>");
                                
                                htmlContent.AppendLine("<h1>HÓA ĐƠN #" + System.Security.SecurityElement.Escape(maHoaDon) + "</h1>");
                                
                                // Thông tin hóa đơn
                                htmlContent.AppendLine("<div class='info-section'>");
                                htmlContent.AppendLine("<table>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Mã Hóa Đơn:</td><td>" + System.Security.SecurityElement.Escape(reader["MaHoaDon"].ToString()) + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Ngày tạo:</td><td>" + System.Security.SecurityElement.Escape(Convert.ToDateTime(reader["NgayTaoHoaDon"]).ToString("dd/MM/yyyy HH:mm")) + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Mã khách hàng:</td><td>" + System.Security.SecurityElement.Escape(reader["MaKhachHang"]?.ToString() ?? "") + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Tên khách hàng:</td><td>" + System.Security.SecurityElement.Escape(reader["TenKhachHang"]?.ToString() ?? "N/A") + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Mã nhân viên:</td><td>" + System.Security.SecurityElement.Escape(reader["MaNhanVien"]?.ToString() ?? "") + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Tên nhân viên:</td><td>" + System.Security.SecurityElement.Escape(reader["TenNhanVien"]?.ToString() ?? "N/A") + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Phương thức thanh toán:</td><td>" + System.Security.SecurityElement.Escape(reader["PhuongThucThanhToan"]?.ToString() ?? "") + "</td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Tổng tiền:</td><td><strong>" + System.Security.SecurityElement.Escape(Convert.ToDecimal(reader["TongTien"]).ToString("N0")) + " VNĐ</strong></td></tr>");
                                htmlContent.AppendLine("<tr><td class='info-label'>Trạng thái:</td><td><strong>" + System.Security.SecurityElement.Escape(reader["TrangThai"]?.ToString() ?? "") + "</strong></td></tr>");
                                htmlContent.AppendLine("</table>");
                                htmlContent.AppendLine("</div>");
                                
                                reader.Close();
                                
                                // Lấy chi tiết hóa đơn
                                string chiTietQuery = @"SELECT cthd.MaXe, xm.TenXe, cthd.SoLuong, cthd.DonGia, cthd.ThanhTien
                                                        FROM ChiTietHoaDon cthd
                                                        JOIN XeMay xm ON cthd.MaXe = xm.MaXe
                                                        WHERE cthd.MaHoaDon = @MaHoaDon";
                                
                                using (SqlCommand chiTietCmd = new SqlCommand(chiTietQuery, conn))
                                {
                                    chiTietCmd.Parameters.AddWithValue("@MaHoaDon", maHoaDonInt);
                                    
                                    using (SqlDataAdapter adapter = new SqlDataAdapter(chiTietCmd))
                                    {
                                        DataTable dtChiTiet = new DataTable();
                                        adapter.Fill(dtChiTiet);
                                        
                                        if (dtChiTiet.Rows.Count > 0)
                                        {
                                            htmlContent.AppendLine("<h2>Chi tiết hóa đơn</h2>");
                                            htmlContent.AppendLine("<table>");
                                            htmlContent.AppendLine("<tr><th>Mã xe</th><th>Tên xe</th><th>Số lượng</th><th>Đơn giá</th><th>Thành tiền</th></tr>");
                                            
                                            decimal tongTien = 0;
                                            foreach (DataRow row in dtChiTiet.Rows)
                                            {
                                                htmlContent.AppendLine("<tr>");
                                                htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(row["MaXe"].ToString()) + "</td>");
                                                htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(row["TenXe"].ToString()) + "</td>");
                                                htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(row["SoLuong"].ToString()) + "</td>");
                                                htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(Convert.ToDecimal(row["DonGia"]).ToString("N0")) + " VNĐ</td>");
                                                htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(Convert.ToDecimal(row["ThanhTien"]).ToString("N0")) + " VNĐ</td>");
                                                htmlContent.AppendLine("</tr>");
                                                tongTien += Convert.ToDecimal(row["ThanhTien"]);
                                            }
                                            
                                            htmlContent.AppendLine("<tr><td colspan='4' style='text-align: right; font-weight: bold;'>Tổng cộng:</td><td style='font-weight: bold;'>" + tongTien.ToString("N0") + " VNĐ</td></tr>");
                                            htmlContent.AppendLine("</table>");
                                        }
                                    }
                                }
                                
                                htmlContent.AppendLine("</body></html>");
                                
                                // Ghi file HTML
                                string tempHtmlFile = Path.Combine(Application.StartupPath, "temp_result.html");
                                File.WriteAllText(tempHtmlFile, htmlContent.ToString(), Encoding.UTF8);
                                
                                // Mở file HTML
                                System.Diagnostics.Process.Start(tempHtmlFile);
                            }
                            else
                            {
                                // Nếu không tìm thấy trong database, thử tìm trong XML
                                TimKiemHoaDonTuXML(maHoaDon);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm hóa đơn từ database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tìm kiếm hóa đơn từ XML (fallback)
        private void TimKiemHoaDonTuXML(string maHoaDon)
        {
            try
            {
                // Đường dẫn tới file XML
                string fileXML = "HoaDon.xml";
                string xmlPath = Path.Combine(Application.StartupPath, fileXML);

                // Kiểm tra file XML có tồn tại không
                if (!File.Exists(xmlPath))
                {
                    MessageBox.Show("File XML không tồn tại. Vui lòng xuất XML hóa đơn trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo một đối tượng XmlDocument
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPath);

                // Dùng XPath để tìm tất cả hóa đơn, sau đó filter theo mã (an toàn hơn)
                XmlNodeList allNodes = xmlDoc.SelectNodes("/NewDataSet/HoaDon");
                List<XmlNode> matchingNodes = new List<XmlNode>();
                
                if (allNodes != null)
                {
                    foreach (XmlNode node in allNodes)
                    {
                        XmlNode maHoaDonNode = node.SelectSingleNode("MaHoaDon");
                        if (maHoaDonNode != null && maHoaDonNode.InnerText.Trim() == maHoaDon)
                        {
                            matchingNodes.Add(node);
                        }
                    }
                }

                // Kiểm tra nếu có kết quả tìm thấy
                if (matchingNodes.Count > 0)
                {
                    // Sử dụng StringBuilder để tạo nội dung HTML
                    StringBuilder htmlContent = new StringBuilder();

                    // Bắt đầu HTML với style
                    htmlContent.AppendLine("<!DOCTYPE html>");
                    htmlContent.AppendLine("<html><head>");
                    htmlContent.AppendLine("<meta charset='UTF-8'>");
                    htmlContent.AppendLine("<title>Hóa đơn " + System.Security.SecurityElement.Escape(maHoaDon) + "</title>");
                    htmlContent.AppendLine("<style>");
                    htmlContent.AppendLine("table { border-collapse: collapse; width: 100%; margin: 20px 0; }");
                    htmlContent.AppendLine("th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }");
                    htmlContent.AppendLine("th { background-color: #4CAF50; color: white; }");
                    htmlContent.AppendLine("tr:nth-child(even) { background-color: #f2f2f2; }");
                    htmlContent.AppendLine("h1 { color: #333; }");
                    htmlContent.AppendLine("</style>");
                    htmlContent.AppendLine("</head><body>");
                    htmlContent.AppendLine("<h1>Hóa đơn " + System.Security.SecurityElement.Escape(maHoaDon) + "</h1>");
                    htmlContent.AppendLine("<table>");
                    htmlContent.AppendLine("<tr><th>Mã Hóa Đơn</th><th>Mã khách hàng</th><th>Ngày tạo</th><th>Hình thức thanh toán</th><th>Tổng tiền</th><th>Trạng thái</th></tr>");

                    // Duyệt qua các hóa đơn tìm được và thêm vào nội dung HTML
                    foreach (XmlNode node in matchingNodes)
                    {
                        htmlContent.AppendLine("<tr>");
                        htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(node.SelectSingleNode("MaHoaDon")?.InnerText ?? "") + "</td>");
                        htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(node.SelectSingleNode("MaKhachHang")?.InnerText ?? "") + "</td>");
                        htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(node.SelectSingleNode("NgayTaoHoaDon")?.InnerText ?? "") + "</td>");
                        htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(node.SelectSingleNode("PhuongThucThanhToan")?.InnerText ?? "") + "</td>");
                        htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(node.SelectSingleNode("TongTien")?.InnerText ?? "0") + "</td>");
                        htmlContent.AppendLine("<td>" + System.Security.SecurityElement.Escape(node.SelectSingleNode("TrangThai")?.InnerText ?? "") + "</td>");
                        htmlContent.AppendLine("</tr>");
                    }

                    // Kết thúc bảng và HTML
                    htmlContent.AppendLine("</table>");
                    htmlContent.AppendLine("</body></html>");

                    // Ghi nội dung HTML ra một file tạm thời
                    string tempHtmlFile = Path.Combine(Application.StartupPath, "temp_result.html");
                    File.WriteAllText(tempHtmlFile, htmlContent.ToString(), Encoding.UTF8);

                    // Mở file HTML bằng trình duyệt mặc định
                    System.Diagnostics.Process.Start(tempHtmlFile);
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy hóa đơn với mã: {maHoaDon}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (XmlException xmlEx)
            {
                MessageBox.Show($"Lỗi khi đọc file XML: {xmlEx.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

