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
    public partial class fFormBenhNhan : Form
    {
        Provider dataProvider = new Provider();
        private string role;
        private string gioiTinh;
        private int IDBN;
        public fFormBenhNhan(string role)
        {
            InitializeComponent();
            this.role = role;
        }

        private void fFormBenhNhan_Load(object sender, EventArgs e)
        {
            loadDgBN();
            Quyen();
            loadCbGioiTinh();
            txtMaBN.Enabled = false;
            dateNgaySinhBN.MaxDate = DateTime.Today;
            dateNgaySinhBN.MinDate = new DateTime(1900, 1, 1);
        }
        private void Quyen()
        {
            if (role == "Admin")
            {
                menuBacsi.Enabled = true;
                menuBenhNhan.Enabled = true;
                menuHoSoKhamBenh.Enabled = true;
                menuLichHen.Enabled = true;
                menuTaiKhoan.Enabled = true;
                menuNhanVien.Enabled = true;
            }
            if (role == "Doctor")
            {
                menuBacsi.Enabled = true;       // thông tin của mình
                menuBenhNhan.Enabled = true;    // xem danh sách bệnh nhân
                menuHoSoKhamBenh.Enabled = true;//khám bệnh nhập hố sơ khám bệnh
                menuLichHen.Enabled = true;    //xem lịch hẹn của mình
                menuTaiKhoan.Enabled = true;  // khong cho tạo/sửa
                menuNhanVien.Enabled = false;
            }
            if (role == "Receptionist")
            {
                menuBacsi.Enabled = false;       // 
                menuBenhNhan.Enabled = true;    // Đăng ký bệnh nhân
                menuHoSoKhamBenh.Enabled = false;// 
                menuLichHen.Enabled = true;     // Tạo lịch hẹn
                menuTaiKhoan.Enabled = false;    // 
                menuNhanVien.Enabled = false;
            }
        }

        private void loadCbGioiTinh()
        {
            DataTable dtGioiTinh = new DataTable();

            dtGioiTinh.Columns.Add("GioiTinhValue", typeof(string));
            dtGioiTinh.Columns.Add("GioiTinhDisplay", typeof(string));

            dtGioiTinh.Rows.Add("Nam", "Nam");
            dtGioiTinh.Rows.Add("Nữ", "Nữ");
            dtGioiTinh.Rows.Add("Khác", "Khác");

            cbGioiTinhBN.DisplayMember = "GioiTinhDisplay"; // Hiển thị "Nam", "Nữ", "Khác"
            cbGioiTinhBN.ValueMember = "GioiTinhValue";   // Gán giá trị thực tế
            cbGioiTinhBN.DataSource = dtGioiTinh;

            cbGioiTinhBN.SelectedIndex = 0;
        }
        private void cbGioiTinhBN_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;

            gioiTinh = comboBox.SelectedValue.ToString(); 
        }

        private DataTable loadDgBN()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.execQuery("select * from patient");
            dgBN.DataSource = dt;
            return dt;
        }

        private void dgBN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowId = e.RowIndex;

            if (rowId < dgBN.RowCount - 1 && rowId >= 0)
            {
                DataGridViewRow row = dgBN.Rows[rowId];
                IDBN = (int)row.Cells["PatientID"].Value;
                txtMaBN.Text = row.Cells["PatientCode"].Value.ToString();
                txtHoTenBN.Text = row.Cells["FullName"].Value.ToString();
                dateNgaySinhBN.Value = DateTime.Parse(row.Cells["BirthDate"].Value.ToString());
                cbGioiTinhBN.Text = row.Cells["Gender"].Value.ToString();
                txtSDTBN.Text = row.Cells["Phone"].Value.ToString();
                txtDiaChiBN.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private string TaoMaBenhNhanNgauNhien()
        {
            Random rand = new Random();
            int soNgauNhien = rand.Next(1000, 9999); // Tạo số từ 1000 đến 9999
            return "BN" + soNgauNhien.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maBenhNhanMoi = TaoMaBenhNhanNgauNhien();
            string ngaySinh = dateNgaySinhBN.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = "insert into Patient(PatientCode,FullName,BirthDate,Gender,Phone,Address) values ('" + maBenhNhanMoi + "', N'" + txtHoTenBN.Text + "', '" + ngaySinh + "', '" + cbGioiTinhBN.Text + "', '" + txtSDTBN.Text + "', N'" + txtDiaChiBN.Text + "')";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgBN();
                MessageBox.Show("Thêm bệnh nhân thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Thêm bệnh nhân không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ngaySinh = dateNgaySinhBN.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = "UPDATE Patient SET " +
                         "FullName = N'" + txtHoTenBN.Text.Trim() + "', " +
                         "BirthDate = '" + ngaySinh + "', " +
                         "Gender = N'" + cbGioiTinhBN.Text.Trim() + "', " +
                         "Phone = '" + txtSDTBN.Text.Trim() + "', " +
                         "Address = N'" + txtDiaChiBN.Text.Trim() + "' " +
                         "WHERE PatientCode = '" + txtMaBN.Text.Trim() + "'";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgBN();
                MessageBox.Show("Sửa bệnh nhân thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Sửa bệnh nhân không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn xoá mã " + txtMaBN.Text + " không?","Thông báo", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE from Patient where PatientCode = '" + txtMaBN.Text + "'";
                int kq = dataProvider.execNonQuery(sql);
                if (kq > 0)
                {
                    loadDgBN();
                    MessageBox.Show("Xoá bệnh nhân thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Xoá bệnh nhân không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private DataTable TimBenhNhan()
        {
            DataTable dt = new DataTable();
            if (string.IsNullOrEmpty(txtTimBN.Text))
            {
                loadDgBN();
            }
            else
            {
                dt = dataProvider.execQuery("SELECT * from Patient where FullName like N'" + txtHoTenBN.Text + "' AND PatientCode like '" + txtMaBN.Text + "'");
                dgBN.DataSource = dt;
            }
            return dt;
        }

        private void txtSDTBN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtTimBN_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (string.IsNullOrEmpty(txtTimBN.Text))
            {
                loadDgBN();
            }
            else
            {
                dt = dataProvider.execQuery("SELECT * from Patient where FullName like N'%" + txtTimBN.Text + "%' OR PatientCode like '%" + txtTimBN.Text + "%'");
                dgBN.DataSource = dt;
            }
        }
    }
}
