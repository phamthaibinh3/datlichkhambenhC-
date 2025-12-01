using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBenhNhan
{
    public partial class fFormBacSi : Form
    {
        private Provider dataProvider = new Provider();
        private int IDBacSi;
        public fFormBacSi()
        {
            InitializeComponent();
        }

        private void fFormBacSi_Load(object sender, EventArgs e)
        {
            loadDgBacSi();
        }

        private DataTable loadDgBacSi()
        {
            DataTable dt = new DataTable();
            dt = dataProvider.execQuery("SELECT * from Doctor");
            dgBacSi.DataSource = dt;
            return dt;
        }

        private void dgBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowId = e.RowIndex;

            if (rowId < dgBacSi.RowCount - 1 && rowId >= 0)
            {
                DataGridViewRow row = dgBacSi.Rows[rowId];
                IDBacSi = (int)row.Cells[0].Value;
                txtHoTenBS.Text = row.Cells[1].Value.ToString();
                txtChuyenKhoaBS.Text = row.Cells[2].Value.ToString();
                txtSDTBS.Text = row.Cells[3].Value.ToString();

            }
        }
        private void txtSDTBS_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnThemBS_Click(object sender, EventArgs e)
        {
            string sql = "Insert into Doctor(fullname,Speciality,Phone) values(N'" + txtHoTenBS.Text + "', N'" + txtChuyenKhoaBS.Text + "', '" + txtSDTBS.Text + "')";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgBacSi();
                MessageBox.Show("Thêm bác sĩ thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Thêm bác sĩ không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaBS_Click(object sender, EventArgs e)
        {
            string sql = "Update Doctor set fullname = N'" + txtHoTenBS.Text + "', Speciality = N'" + txtChuyenKhoaBS.Text + "', Phone = '" + txtSDTBS.Text + "' where DoctorID = " + IDBacSi + "";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgBacSi();
                MessageBox.Show("Sửa bác sĩ thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Sửa bác sĩ không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaBS_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xoá Tên " + txtHoTenBS.Text + " không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE from Doctor where DoctorID = '" + IDBacSi + "'";
                int kq = dataProvider.execNonQuery(sql);
                if (kq > 0)
                {
                    loadDgBacSi();
                    MessageBox.Show("Xoá bác sĩ thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Xoá bác sĩ không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtTimBS_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (string.IsNullOrEmpty(txtTimBS.Text))
            {
                loadDgBacSi();
            }
            else
            {
                dt = dataProvider.execQuery("select * from doctor where fullname like N'%" + txtTimBS.Text + "%' OR Speciality like N'%" + txtTimBS.Text + "%'");
                dgBacSi.DataSource = dt;
            }
        }
    }
}
