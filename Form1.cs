using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace QuanLyBenhNhan
{
    public partial class Form1 : Form
    {
        Provider dataProvider = new Provider();
        public Form1()
        {
            InitializeComponent();
            txtTaiKhoan.Text = "thaibinh"; 
            txtMatKhau.Text = "1";
            txtMatKhau.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
            "Bạn có chắc muốn thoát ứng dụng?",
            "Xác nhận thoát",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
    );

            if (confirm == DialogResult.Yes)
            {
                System.Windows.Forms.Application.Exit();
            }
        }

        private bool checkNull()
        {
            if (string.IsNullOrEmpty(txtTaiKhoan.Text) || string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (!checkNull()) return;

            string tenTK = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            string sql = "SELECT Role FROM UserAccount WHERE Username = N'" + tenTK + "' AND PasswordHash = N'" + matKhau + "'";

            try
            {
                object result = dataProvider.execScaler(sql);

                if (result != null)
                {
                    string role = result.ToString();

                    string username = tenTK;

                    //MessageBox.Show($"Đăng nhập thành công!\n" +
                    //                $"Tên đăng nhập: {username}\n" +
                    //                $"Quyền: {role}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    fMain f = new fMain(username, role);

                    this.Hide();
                    f.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác. Vui lòng thử lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTaiKhoan.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối hoặc truy vấn CSDL: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTaiKhoan.Focus();
            }
        }
    }
}
