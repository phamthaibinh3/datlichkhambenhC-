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
    public partial class fFormTaiKhoan : Form
    {
        private Provider dataProvider = new Provider();
        private int maTaiKhoan;
        public fFormTaiKhoan()
        {
            InitializeComponent();
        }

        private void fFormTaiKhoan_Load(object sender, EventArgs e)
        {
            loadDgTaiKhoan();
            loadCbQuyen();
        }
        private DataTable loadDgTaiKhoan()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.execQuery("Select * from UserAccount");
            dgTaiKhoan.DataSource = dt;
            return dt;
        }
        private void loadCbQuyen()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("QuyenValue", typeof(string));
            dt.Columns.Add("QuyenDisplay", typeof(string));

            dt.Rows.Add("Admin", "Admin");
            dt.Rows.Add("Bác sĩ", "Bác sĩ");
            dt.Rows.Add("Nhân viên", "Nhân viên");

            cbQuyen.DisplayMember = "QuyenDisplay"; 
            cbQuyen.ValueMember = "QuyenValue";  
            cbQuyen.DataSource = dt;

            cbQuyen.SelectedIndex = 0;

        }

        private void cbQuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;

            cbQuyen.Text = comboBox.SelectedValue.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = "insert into UserAccount(Username,PasswordHash,Role) values ('"+txtTaiKhoan.Text+"', '"+txtMatKhau.Text+"', '"+cbQuyen.Text+"')";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgTaiKhoan();
                MessageBox.Show("Thêm tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Thêm tài khoản không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = "update UserAccount set Username = '"+txtTaiKhoan.Text+ "', PasswordHash = '"+txtMatKhau.Text+"', role = '"+cbQuyen.Text+ "' where UserID = "+ maTaiKhoan;
            int kq = dataProvider.execNonQuery(sql);
            if(kq > 0)
            {
                loadDgTaiKhoan();
                MessageBox.Show("Sửa tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Sửa tài khoản không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xoá mã  không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE from UserAccount where UserID = '" + maTaiKhoan + "'";
                int kq = dataProvider.execNonQuery(sql);
                if (kq > 0)
                {
                    loadDgTaiKhoan();
                    MessageBox.Show("Xoá tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Xoá tài khoản không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowId = e.RowIndex;
            if(rowId < dgTaiKhoan.RowCount -1 && rowId >= 0)
            {
                DataGridViewRow row = dgTaiKhoan.Rows[rowId];
                maTaiKhoan = (int)row.Cells[0].Value;
                txtTaiKhoan.Text = row.Cells[1].Value.ToString();
                txtMatKhau.Text = row.Cells[2].Value.ToString();
                cbQuyen.Text = row.Cells[3].Value.ToString();
            }
        }
    }
}
