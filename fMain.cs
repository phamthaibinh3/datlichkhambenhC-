using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBenhNhan
{
    public partial class fMain : Form
    {
        private string username;
        private string role;
        public fMain(string username, string role)
        {
            InitializeComponent();
            this.username = username;
            this.role = role;
            hienLoiChao();
            Quyen();
        }

        private void hienLoiChao()
        {
            lbChao.Text = "Chào " + username +" đến với chúng tôi bạn đăng nhập với quyền: " + role;
        }

        private void fMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void Quyen()
        {
            if(role == "Admin")
            {
                menuBacsi.Enabled = true;
                menuBenhNhan.Enabled = true;
                menuHoSoKhamBenh.Enabled = true;
                menuLichHen.Enabled = true;
                menuTaiKhoan.Enabled = true;
                menuNhanVien.Enabled = true;
            }
            if(role == "Doctor")
            {
                menuBacsi.Enabled = true;       // thông tin của mình
                menuBenhNhan.Enabled = true;    // xem danh sách bệnh nhân
                menuHoSoKhamBenh.Enabled = true;//khám bệnh nhập hố sơ khám bệnh
                menuLichHen.Enabled = true;    //xem lịch hẹn của mình
                menuTaiKhoan.Enabled = true;  // khong cho tạo/sửa
                menuNhanVien.Enabled = false;
            }
            if(role == "Receptionist")
            {
                menuBacsi.Enabled = false;       // 
                menuBenhNhan.Enabled = true;    // Đăng ký bệnh nhân
                menuHoSoKhamBenh.Enabled = false;// 
                menuLichHen.Enabled = true;     // Tạo lịch hẹn
                menuTaiKhoan.Enabled = false;    // 
                menuNhanVien.Enabled = false;
            }
        }

        private void menuBenhNhan_Click(object sender, EventArgs e)
        {
            fFormBenhNhan f = new fFormBenhNhan(role);
            f.ShowDialog();
        }

        private void menuBacsi_Click(object sender, EventArgs e)
        {
            fFormBacSi f = new fFormBacSi();
            f.ShowDialog();
        }

        private void menuLichHen_Click(object sender, EventArgs e)
        {
            fFormLichHen f = new fFormLichHen();
            f.ShowDialog();
        }

        private void menuHoSoKhamBenh_Click(object sender, EventArgs e)
        {
            fFormHoSoBenhAn f = new fFormHoSoBenhAn();
            f.ShowDialog();
        }

        private void menuTaiKhoan_Click(object sender, EventArgs e)
        {
            fFormTaiKhoan f = new fFormTaiKhoan();
            f.ShowDialog();
        }
    }
}
