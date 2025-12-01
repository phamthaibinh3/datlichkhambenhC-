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
    public partial class fFormHoSoBenhAn : Form
    {
        private Provider dataProvider = new Provider();
        private int maBenhNhan;
        private int maBacSi;
        private int maHoSoBenhAn;
        public fFormHoSoBenhAn()
        {
            InitializeComponent();
        }

        public fFormHoSoBenhAn(int patientId, int doctorId) : this() // Gọi Constructor mặc định
        {
            this.maBenhNhan = patientId;
            this.maBacSi = doctorId;

            // Khi form load, gọi hàm thiết lập giá trị cho ComboBox (xem bước 2)
            this.Load += (sender, e) =>
            {
                // Thiết lập giá trị cho ComboBox dựa trên ID truyền vào
                SetComboBoxValues(patientId, doctorId);
            };
        }
        private void SetComboBoxValues(int patientId, int doctorId)
        {
            // Thiết lập SelectedValue sẽ tự động cập nhật maBenhNhan/maBacSi
            // Sử dụng FindItemWithExactString hoặc set SelectedValue

            // Nếu bạn dùng DataSource là DataTable, cách đơn giản nhất là set SelectedValue
            cbBenhNhan.SelectedValue = patientId;
            cbBacSi.SelectedValue = doctorId;

            // Khóa các ô này lại (tùy chọn)
            cbBenhNhan.Enabled = false;
            cbBacSi.Enabled = false;
        }

        private void fFormHoSoBenhAn_Load(object sender, EventArgs e)
        {
            loadDgHoSoBenhAn();
            loadCbBenhNhan();
            loadCbBacSi();
        }

        private DataTable loadDgHoSoBenhAn()
        {
            DataTable dt = new DataTable();
            string sql = "Select M.RecordID,P.FullName as [Họ tên bệnh nhân],D.Fullname as [Họ tên bác sĩ] ,M.Diagnosis as [Chuẩn đoán],M.Prescription as [Toa thuốc],M.VisitDate [Ngày khám] from MedicalRecord M JOIN Patient P ON M.PatientID = P.PatientID LEFT JOIN Doctor D ON M.DoctorID = D.DoctorID ";
            dt = dataProvider.execQuery(sql);
            dgHoSoBenhAn.DataSource = dt;
            return dt;
        }
        private void loadCbBenhNhan()
        {
            DataTable dt = new DataTable();
            string sql = "Select * from Patient order by fullname desc";
            dt = dataProvider.execQuery(sql);
            cbBenhNhan.DisplayMember = "FullName";
            cbBenhNhan.ValueMember = "PatientID";
            cbBenhNhan.DataSource = dt;
        }
        private void loadCbBacSi()
        {
            DataTable dt = new DataTable();
            string sql = "Select * from Doctor order by fullname desc";
            dt = dataProvider.execQuery(sql);
            cbBacSi.DisplayMember = "FullName";
            cbBacSi.ValueMember = "DoctorID";
            cbBacSi.DataSource = dt;
        }

        private void cbBenhNhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            maBenhNhan = Convert.ToInt32(comboBox.SelectedValue);
        }

        private void cbBacSi_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            maBacSi = Convert.ToInt32(comboBox.SelectedValue);
        }

        private void dgHoSoBenhAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowId = e.RowIndex;
            if(rowId < dgHoSoBenhAn.RowCount - 1 && rowId >= 0)
            {
                DataGridViewRow row = dgHoSoBenhAn.Rows[rowId];
                maHoSoBenhAn = (int)row.Cells[0].Value;
                cbBenhNhan.Text = row.Cells[1].Value.ToString();
                cbBacSi.Text = row.Cells[2].Value.ToString();
                txtChuanDoan.Text = row.Cells[3].Value.ToString();
                txtToaThuoc.Text = row.Cells[4].Value.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ngayKham = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = "insert into MedicalRecord(PatientID,DoctorID,VisitDate,Diagnosis,Prescription) values(" + maBenhNhan + "," + maBacSi + ",'" + ngayKham + "',N'" + txtChuanDoan.Text + "',N'" + txtToaThuoc.Text + "')";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgHoSoBenhAn();
                MessageBox.Show("Thêm hồ sơ bệnh án thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Thêm hồ sơ bệnh án không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (maHoSoBenhAn <= 0)
            {
                MessageBox.Show("Vui lòng chọn lịch hẹn cần sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ngayKham = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string sql = "UPDATE MedicalRecord SET " +
                         "PatientID = " + maBenhNhan + ", " +
                         "DoctorID = " + maBacSi + ", " +
                         "VisitDate = '" + ngayKham + "', " +
                         "Diagnosis = N'" + txtChuanDoan.Text + "', " +
                         "Prescription = N'" + txtToaThuoc.Text + "' " +
                         "WHERE RecordID = " + maHoSoBenhAn;

            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgHoSoBenhAn();
                MessageBox.Show("Sửa hồ sơ bệnh án thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Sửa hồ sơ bệnh án không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xoá không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE from MedicalRecord where RecordID = '" + maHoSoBenhAn + "'";
                int kq = dataProvider.execNonQuery(sql);
                if (kq > 0)
                {
                    loadDgHoSoBenhAn();
                    MessageBox.Show("Xoá hồ sơ bệnh án thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Xoá hồ sơ bệnh án không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
