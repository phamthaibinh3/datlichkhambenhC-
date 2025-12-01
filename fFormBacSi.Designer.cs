namespace QuanLyBenhNhan
{
    partial class fFormBacSi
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHoTenBS = new System.Windows.Forms.TextBox();
            this.txtChuyenKhoaBS = new System.Windows.Forms.TextBox();
            this.txtTimBS = new System.Windows.Forms.TextBox();
            this.txtSDTBS = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnThemBS = new System.Windows.Forms.Button();
            this.btnSuaBS = new System.Windows.Forms.Button();
            this.btnXoaBS = new System.Windows.Forms.Button();
            this.dgBacSi = new System.Windows.Forms.DataGridView();
            this.DoctorID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Speciality = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgBacSi)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Họ Tên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(26, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Chuyên khoa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(26, 169);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số điện thoại";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(26, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tìm bác sĩ";
            // 
            // txtHoTenBS
            // 
            this.txtHoTenBS.Location = new System.Drawing.Point(113, 88);
            this.txtHoTenBS.Name = "txtHoTenBS";
            this.txtHoTenBS.Size = new System.Drawing.Size(310, 20);
            this.txtHoTenBS.TabIndex = 4;
            // 
            // txtChuyenKhoaBS
            // 
            this.txtChuyenKhoaBS.Location = new System.Drawing.Point(113, 126);
            this.txtChuyenKhoaBS.Name = "txtChuyenKhoaBS";
            this.txtChuyenKhoaBS.Size = new System.Drawing.Size(310, 20);
            this.txtChuyenKhoaBS.TabIndex = 5;
            // 
            // txtTimBS
            // 
            this.txtTimBS.Location = new System.Drawing.Point(113, 221);
            this.txtTimBS.Name = "txtTimBS";
            this.txtTimBS.Size = new System.Drawing.Size(310, 20);
            this.txtTimBS.TabIndex = 7;
            this.txtTimBS.TextChanged += new System.EventHandler(this.txtTimBS_TextChanged);
            // 
            // txtSDTBS
            // 
            this.txtSDTBS.Location = new System.Drawing.Point(113, 167);
            this.txtSDTBS.Name = "txtSDTBS";
            this.txtSDTBS.Size = new System.Drawing.Size(310, 20);
            this.txtSDTBS.TabIndex = 6;
            this.txtSDTBS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSDTBS_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(291, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(181, 31);
            this.label5.TabIndex = 8;
            this.label5.Text = "Quản lý bác sĩ";
            // 
            // btnThemBS
            // 
            this.btnThemBS.Location = new System.Drawing.Point(678, 90);
            this.btnThemBS.Name = "btnThemBS";
            this.btnThemBS.Size = new System.Drawing.Size(75, 23);
            this.btnThemBS.TabIndex = 9;
            this.btnThemBS.Text = "Thêm";
            this.btnThemBS.UseVisualStyleBackColor = true;
            this.btnThemBS.Click += new System.EventHandler(this.btnThemBS_Click);
            // 
            // btnSuaBS
            // 
            this.btnSuaBS.Location = new System.Drawing.Point(678, 152);
            this.btnSuaBS.Name = "btnSuaBS";
            this.btnSuaBS.Size = new System.Drawing.Size(75, 23);
            this.btnSuaBS.TabIndex = 10;
            this.btnSuaBS.Text = "Sửa";
            this.btnSuaBS.UseVisualStyleBackColor = true;
            this.btnSuaBS.Click += new System.EventHandler(this.btnSuaBS_Click);
            // 
            // btnXoaBS
            // 
            this.btnXoaBS.Location = new System.Drawing.Point(678, 219);
            this.btnXoaBS.Name = "btnXoaBS";
            this.btnXoaBS.Size = new System.Drawing.Size(75, 23);
            this.btnXoaBS.TabIndex = 11;
            this.btnXoaBS.Text = "Xoá";
            this.btnXoaBS.UseVisualStyleBackColor = true;
            this.btnXoaBS.Click += new System.EventHandler(this.btnXoaBS_Click);
            // 
            // dgBacSi
            // 
            this.dgBacSi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgBacSi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgBacSi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DoctorID,
            this.FullName,
            this.Speciality,
            this.Phone});
            this.dgBacSi.Location = new System.Drawing.Point(29, 290);
            this.dgBacSi.Name = "dgBacSi";
            this.dgBacSi.Size = new System.Drawing.Size(724, 203);
            this.dgBacSi.TabIndex = 12;
            this.dgBacSi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgBacSi_CellClick);
            // 
            // DoctorID
            // 
            this.DoctorID.DataPropertyName = "DoctorID";
            this.DoctorID.HeaderText = "DoctorID";
            this.DoctorID.Name = "DoctorID";
            this.DoctorID.Visible = false;
            // 
            // FullName
            // 
            this.FullName.DataPropertyName = "FullName";
            this.FullName.HeaderText = "Họ và tên";
            this.FullName.Name = "FullName";
            // 
            // Speciality
            // 
            this.Speciality.DataPropertyName = "Speciality";
            this.Speciality.HeaderText = "Chuyên khoa";
            this.Speciality.Name = "Speciality";
            // 
            // Phone
            // 
            this.Phone.DataPropertyName = "Phone";
            this.Phone.HeaderText = "Số điện thoại";
            this.Phone.Name = "Phone";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýToolStripMenuItem,
            this.hệThốngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 13;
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
            this.menuBacsi.Size = new System.Drawing.Size(168, 22);
            this.menuBacsi.Text = "Bác sĩ";
            // 
            // menuBenhNhan
            // 
            this.menuBenhNhan.Name = "menuBenhNhan";
            this.menuBenhNhan.Size = new System.Drawing.Size(168, 22);
            this.menuBenhNhan.Text = "Bệnh nhân";
            // 
            // menuNhanVien
            // 
            this.menuNhanVien.Name = "menuNhanVien";
            this.menuNhanVien.Size = new System.Drawing.Size(168, 22);
            this.menuNhanVien.Text = "Nhân viên";
            // 
            // menuLichHen
            // 
            this.menuLichHen.Name = "menuLichHen";
            this.menuLichHen.Size = new System.Drawing.Size(168, 22);
            this.menuLichHen.Text = "Lịch hẹn";
            // 
            // menuHoSoKhamBenh
            // 
            this.menuHoSoKhamBenh.Name = "menuHoSoKhamBenh";
            this.menuHoSoKhamBenh.Size = new System.Drawing.Size(168, 22);
            this.menuHoSoKhamBenh.Text = "Hồ sơ khám bệnh";
            // 
            // menuTaiKhoan
            // 
            this.menuTaiKhoan.Name = "menuTaiKhoan";
            this.menuTaiKhoan.Size = new System.Drawing.Size(168, 22);
            this.menuTaiKhoan.Text = "Tài khoản";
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
            // fFormBacSi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 505);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.dgBacSi);
            this.Controls.Add(this.btnXoaBS);
            this.Controls.Add(this.btnSuaBS);
            this.Controls.Add(this.btnThemBS);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtTimBS);
            this.Controls.Add(this.txtSDTBS);
            this.Controls.Add(this.txtChuyenKhoaBS);
            this.Controls.Add(this.txtHoTenBS);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "fFormBacSi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý bác sĩ";
            this.Load += new System.EventHandler(this.fFormBacSi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgBacSi)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHoTenBS;
        private System.Windows.Forms.TextBox txtChuyenKhoaBS;
        private System.Windows.Forms.TextBox txtTimBS;
        private System.Windows.Forms.TextBox txtSDTBS;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnThemBS;
        private System.Windows.Forms.Button btnSuaBS;
        private System.Windows.Forms.Button btnXoaBS;
        private System.Windows.Forms.DataGridView dgBacSi;
        private System.Windows.Forms.DataGridViewTextBoxColumn DoctorID;
        private System.Windows.Forms.DataGridViewTextBoxColumn FullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Speciality;
        private System.Windows.Forms.DataGridViewTextBoxColumn Phone;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuBacsi;
        private System.Windows.Forms.ToolStripMenuItem menuBenhNhan;
        private System.Windows.Forms.ToolStripMenuItem menuNhanVien;
        private System.Windows.Forms.ToolStripMenuItem menuLichHen;
        private System.Windows.Forms.ToolStripMenuItem menuHoSoKhamBenh;
        private System.Windows.Forms.ToolStripMenuItem menuTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
    }
}