
namespace QuanLyBanXeMay
{
    partial class Form_QuanLy
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_QuanLy));
            this.menuquanlycaphe = new System.Windows.Forms.MenuStrip();
            this.quảnLýLịchLàmViệcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýNhânViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýBànToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xemThốngKêVàBáoCáoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tìmKiếmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.menuquanlycaphe.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuquanlycaphe
            // 
            this.menuquanlycaphe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.menuquanlycaphe.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuquanlycaphe.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuquanlycaphe.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýLịchLàmViệcToolStripMenuItem,
            this.quảnLýNhânViênToolStripMenuItem,
            this.quảnLýBànToolStripMenuItem,
            this.xemThốngKêVàBáoCáoToolStripMenuItem,
            this.tìmKiếmToolStripMenuItem});
            this.menuquanlycaphe.Location = new System.Drawing.Point(0, 0);
            this.menuquanlycaphe.Name = "menuquanlycaphe";
            this.menuquanlycaphe.Padding = new System.Windows.Forms.Padding(6, 2, 0, 2);
            this.menuquanlycaphe.Size = new System.Drawing.Size(1121, 31);
            this.menuquanlycaphe.TabIndex = 0;
            this.menuquanlycaphe.Text = "menuStrip1";
            // 
            // quảnLýLịchLàmViệcToolStripMenuItem
            // 
            this.quảnLýLịchLàmViệcToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("quảnLýLịchLàmViệcToolStripMenuItem.Image")));
            this.quảnLýLịchLàmViệcToolStripMenuItem.Name = "quảnLýLịchLàmViệcToolStripMenuItem";
            this.quảnLýLịchLàmViệcToolStripMenuItem.Size = new System.Drawing.Size(142, 27);
            this.quảnLýLịchLàmViệcToolStripMenuItem.Text = "Lịch làm việc";
            this.quảnLýLịchLàmViệcToolStripMenuItem.Click += new System.EventHandler(this.quảnLýLịchLàmViệcToolStripMenuItem_Click);
            // 
            // quảnLýNhânViênToolStripMenuItem
            // 
            this.quảnLýNhânViênToolStripMenuItem.Name = "quảnLýNhânViênToolStripMenuItem";
            this.quảnLýNhânViênToolStripMenuItem.Size = new System.Drawing.Size(165, 27);
            this.quảnLýNhânViênToolStripMenuItem.Text = "Quản lý nhân viên";
            this.quảnLýNhânViênToolStripMenuItem.Click += new System.EventHandler(this.quảnLýNhânViênToolStripMenuItem_Click);
            // 
            // quảnLýBànToolStripMenuItem
            // 
            this.quảnLýBànToolStripMenuItem.Name = "quảnLýBànToolStripMenuItem";
            this.quảnLýBànToolStripMenuItem.Size = new System.Drawing.Size(97, 27);
            this.quảnLýBànToolStripMenuItem.Text = "Bán hàng";
            this.quảnLýBànToolStripMenuItem.Click += new System.EventHandler(this.quảnLýBànToolStripMenuItem_Click);
            // 
            // xemThốngKêVàBáoCáoToolStripMenuItem
            // 
            this.xemThốngKêVàBáoCáoToolStripMenuItem.Name = "xemThốngKêVàBáoCáoToolStripMenuItem";
            this.xemThốngKêVàBáoCáoToolStripMenuItem.Size = new System.Drawing.Size(172, 27);
            this.xemThốngKêVàBáoCáoToolStripMenuItem.Text = "Thống kê doanh số";
            this.xemThốngKêVàBáoCáoToolStripMenuItem.Click += new System.EventHandler(this.xemThốngKêVàBáoCáoToolStripMenuItem_Click);
            // 
            // tìmKiếmToolStripMenuItem
            // 
            this.tìmKiếmToolStripMenuItem.Name = "tìmKiếmToolStripMenuItem";
            this.tìmKiếmToolStripMenuItem.Size = new System.Drawing.Size(145, 27);
            this.tìmKiếmToolStripMenuItem.Text = "Quản lý xe máy";
            this.tìmKiếmToolStripMenuItem.Click += new System.EventHandler(this.tìmKiếmToolStripMenuItem_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 31);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1121, 597);
            this.pnlContent.TabIndex = 1;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            // 
            // Form_QuanLy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1121, 628);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.menuquanlycaphe);
            this.MainMenuStrip = this.menuquanlycaphe;
            this.Name = "Form_QuanLy";
            this.Text = "Hệ thống quản lý bán xe máy";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_QuanLy_Load);
            this.menuquanlycaphe.ResumeLayout(false);
            this.menuquanlycaphe.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuquanlycaphe;
        private System.Windows.Forms.ToolStripMenuItem quảnLýLịchLàmViệcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýNhânViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýBànToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xemThốngKêVàBáoCáoToolStripMenuItem;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.ToolStripMenuItem tìmKiếmToolStripMenuItem;
    }
}