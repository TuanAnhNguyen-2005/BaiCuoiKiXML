using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanXeMay
{
    public partial class Form_QuanLy : Form
    {
        public Form_QuanLy()
        {
            InitializeComponent();
        }
        private void Hienthiformcon (Form childForm)
        {
            // Đảm bảo đóng form cũ trước khi mở form mới
            foreach (Control ctrl in pnlContent.Controls)
            {
                if (ctrl is Form form)
                {
                    form.Close();
                }
            }
            // Đặt form con vào panel
            childForm.TopLevel = false;  // Đảm bảo không phải là một form độc lập
            childForm.FormBorderStyle = FormBorderStyle.None; // Ẩn viền của form
            childForm.Dock = DockStyle.Fill; // Để form chiếm hết diện tích panel
            pnlContent.Controls.Add(childForm); // Thêm form vào panel
            childForm.Show(); // Hiển thị form con
        }

        private void Form_QuanLy_Load(object sender, EventArgs e)
        {
            // Vẽ background gradient cho form
            this.Paint += Form_QuanLy_Paint;
            
            // Áp dụng phân quyền dựa trên vai trò
            ApplyPermissions();
        }
        
        private void ApplyPermissions()
        {
            // Chủ cửa hàng: Tất cả quyền
            if (CurrentUser.IsChuCuaHang())
            {
                // Hiển thị tất cả menu items
                quảnLýLịchLàmViệcToolStripMenuItem.Visible = true;
                quảnLýNhânViênToolStripMenuItem.Visible = true;
                quảnLýBànToolStripMenuItem.Visible = true;
                xemThốngKêVàBáoCáoToolStripMenuItem.Visible = true;
                tìmKiếmToolStripMenuItem.Visible = true;
                return;
            }
            
            // Quản lý: Hầu hết quyền, trừ một số quyền của chủ
            if (CurrentUser.IsQuanLy())
            {
                quảnLýLịchLàmViệcToolStripMenuItem.Visible = true;
                quảnLýNhânViênToolStripMenuItem.Visible = true;
                quảnLýBànToolStripMenuItem.Visible = true;
                xemThốngKêVàBáoCáoToolStripMenuItem.Visible = true;
                tìmKiếmToolStripMenuItem.Visible = true;
                return;
            }
            
            // Nhân viên: Chỉ bán hàng, xem thống kê, quản lý xe máy (xem)
            if (CurrentUser.IsNhanVien())
            {
                quảnLýLịchLàmViệcToolStripMenuItem.Visible = false; // Không quản lý lịch làm việc
                quảnLýNhânViênToolStripMenuItem.Visible = false; // Không quản lý nhân viên
                quảnLýBànToolStripMenuItem.Visible = true; // Có thể bán hàng
                xemThốngKêVàBáoCáoToolStripMenuItem.Visible = true; // Có thể xem thống kê
                tìmKiếmToolStripMenuItem.Visible = true; // Có thể xem quản lý xe máy
                return;
            }
            
            // Mặc định: Ẩn tất cả nếu không xác định được vai trò
            quảnLýLịchLàmViệcToolStripMenuItem.Visible = false;
            quảnLýNhânViênToolStripMenuItem.Visible = false;
            quảnLýBànToolStripMenuItem.Visible = false;
            xemThốngKêVàBáoCáoToolStripMenuItem.Visible = false;
            tìmKiếmToolStripMenuItem.Visible = false;
        }

        private void Form_QuanLy_Paint(object sender, PaintEventArgs e)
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

        private void quảnLýLịchLàmViệcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // show form con quản lý lịch làm việc (Thêm sửa xóa, hiển thị dữ liệu lên datagridview)
            Form_Lichlamviec form = new Form_Lichlamviec();
            Hienthiformcon(form);
        }


        private void quảnLýBànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_QLBan form = new Form_QLBan();
            Hienthiformcon(form);
        }

        private void xemThốngKêVàBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_ThongKe form = new Form_ThongKe();
            Hienthiformcon(form);
        }

        private void tìmKiếmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_QLSanpham form = new Form_QLSanpham();
            Hienthiformcon(form);
        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_QLNhanVien form = new Form_QLNhanVien();
            Hienthiformcon(form);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            // Vẽ gradient background cho panel content
            Panel panel = sender as Panel;
            if (panel != null)
            {
                Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    Color.White,
                    Color.FromArgb(255, 250, 245, 240), // Màu kem nhạt
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
        }
    }
}
