namespace QuanLyBenhNhan
{
    partial class fMain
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.quảnLýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBacsi = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBenhNhan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLichHen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHoSoKhamBenh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbChao = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýToolStripMenuItem,
            this.hệThốngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(982, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // quảnLýToolStripMenuItem
            // 
            this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuBacsi,
            this.menuBenhNhan,
            this.menuNhanVien,
            this.menuLichHen,
            this.menuHoSoKhamBenh,
            this.menuTaiKhoan});
            this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            this.quảnLýToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.quảnLýToolStripMenuItem.Text = "Quản lý";
            // 
            // menuBacsi
            // 
            this.menuBacsi.Name = "menuBacsi";
            this.menuBacsi.Size = new System.Drawing.Size(180, 22);
            this.menuBacsi.Text = "Bác sĩ";
            this.menuBacsi.Click += new System.EventHandler(this.menuBacsi_Click);
            // 
            // menuBenhNhan
            // 
            this.menuBenhNhan.Name = "menuBenhNhan";
            this.menuBenhNhan.Size = new System.Drawing.Size(180, 22);
            this.menuBenhNhan.Text = "Bệnh nhân";
            this.menuBenhNhan.Click += new System.EventHandler(this.menuBenhNhan_Click);
            // 
            // menuNhanVien
            // 
            this.menuNhanVien.Name = "menuNhanVien";
            this.menuNhanVien.Size = new System.Drawing.Size(180, 22);
            this.menuNhanVien.Text = "Nhân viên";
            // 
            // menuLichHen
            // 
            this.menuLichHen.Name = "menuLichHen";
            this.menuLichHen.Size = new System.Drawing.Size(180, 22);
            this.menuLichHen.Text = "Lịch hẹn";
            this.menuLichHen.Click += new System.EventHandler(this.menuLichHen_Click);
            // 
            // menuHoSoKhamBenh
            // 
            this.menuHoSoKhamBenh.Name = "menuHoSoKhamBenh";
            this.menuHoSoKhamBenh.Size = new System.Drawing.Size(180, 22);
            this.menuHoSoKhamBenh.Text = "Hồ sơ khám bệnh";
            this.menuHoSoKhamBenh.Click += new System.EventHandler(this.menuHoSoKhamBenh_Click);
            // 
            // menuTaiKhoan
            // 
            this.menuTaiKhoan.Name = "menuTaiKhoan";
            this.menuTaiKhoan.Size = new System.Drawing.Size(180, 22);
            this.menuTaiKhoan.Text = "Tài khoản";
            this.menuTaiKhoan.Click += new System.EventHandler(this.menuTaiKhoan_Click);
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đăngXuấtToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.thoátToolStripMenuItem.Text = "Thoát";
            // 
            // lbChao
            // 
            this.lbChao.AutoSize = true;
            this.lbChao.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbChao.Location = new System.Drawing.Point(12, 241);
            this.lbChao.Name = "lbChao";
            this.lbChao.Size = new System.Drawing.Size(480, 33);
            this.lbChao.TabIndex = 1;
            this.lbChao.Text = "Chào mừng bạn đến với chúng tôi";
            // 
            // fMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 565);
            this.Controls.Add(this.lbChao);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "fMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "fMain";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.fMain_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuBacsi;
        private System.Windows.Forms.ToolStripMenuItem menuBenhNhan;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.Label lbChao;
        private System.Windows.Forms.ToolStripMenuItem menuLichHen;
        private System.Windows.Forms.ToolStripMenuItem menuHoSoKhamBenh;
        private System.Windows.Forms.ToolStripMenuItem menuTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem menuNhanVien;
    }
}