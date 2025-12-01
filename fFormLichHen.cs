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
    public partial class fFormLichHen : Form
    {
        private Provider dataProvider = new Provider();
        private int maBenhNhan;
        private int maBacSi;
        private int maLichHen;
        public fFormLichHen()
        {
            InitializeComponent();
            dateLichHen.MinDate = DateTime.Today;
            
        }
        private void fFormLichHen_Load(object sender, EventArgs e)
        {
            loadDgLichHen();
            loadCbBenhNhan();
            loadCbBacSi();
            loadCbTrangThai();
        }
        private DataTable loadDgLichHen()
        {
            DataTable dt = new DataTable();

            string sql = "SELECT " +
                 // ⭐ THÊM AppointmentID (column index 0)
                 "A.AppointmentID, " +
                 "P.FullName AS [Tên Bệnh Nhân], " + // index 1
                 "D.FullName AS [Tên Bác Sĩ], " +     // index 2
                 "A.AppointmentDate AS [Ngày Hẹn], " +// index 3
                 "A.Reason AS [Lý Do], " +            // index 4
                 "A.Status AS [Trạng Thái] " +        // index 5
                 "FROM Appointment A " +
                 "JOIN Patient P ON A.PatientID = P.PatientID " +
                 "LEFT JOIN Doctor D ON A.DoctorID = D.DoctorID " +
                 "ORDER BY A.AppointmentDate DESC";

            try
            {
                dt = dataProvider.execQuery(sql);

                dgLichHen.DataSource = dt; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch hẹn: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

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
        private void loadCbTrangThai()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("TrangThaiValue", typeof(string));
            dt.Columns.Add("TrangThaiDisplay", typeof(string));

            dt.Rows.Add("Chưa giải quyết", "Chưa giải quyết");
            dt.Rows.Add("Xong", "Xong");

            cbTrangThai.DisplayMember = "TrangThaiDisplay"; 
            cbTrangThai.ValueMember = "TrangThaiValue";  
            cbTrangThai.DataSource = dt;

            cbTrangThai.SelectedIndex = 0;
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
        private void dgLichHen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowId = e.RowIndex;
            if(rowId < dgLichHen.RowCount -1 && rowId >= 0)
            {
                DataGridViewRow row = dgLichHen.Rows[rowId];
                maLichHen = Convert.ToInt32(row.Cells[0].Value);
                cbBenhNhan.Text = row.Cells[1].Value.ToString(); 
                cbBacSi.Text = row.Cells[2].Value.ToString();    
                //dateLichHen.Value = DateTime.Parse(row.Cells[3].Value.ToString()); 
                txtLyDo.Text = row.Cells[4].Value.ToString();                     
                cbTrangThai.Text = row.Cells[5].Value.ToString();
                if (cbTrangThai.Text == "Chưa giải quyết")
                {
                    btnTaoHoSo.Enabled = true;
                }
                else 
                {
                    btnTaoHoSo.Enabled = false;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string lichHen = dateLichHen.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = "insert into Appointment(PatientID,DoctorID,AppointmentDate,Reason,Status) values("+maBenhNhan+","+maBacSi+",'"+lichHen+"',N'"+txtLyDo.Text+ "',N'Chưa giải quyết')";
            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgLichHen();
                MessageBox.Show("Thêm lịch hẹn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Thêm lịch hẹn không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maLichHen <= 0)
            {
                MessageBox.Show("Vui lòng chọn lịch hẹn cần sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đảm bảo Lý do (Reason) được thêm N' nếu có ký tự tiếng Việt
            string lichHen = dateLichHen.Value.ToString("yyyy-MM-dd HH:mm:ss");

            // ⭐ SỬA LỖI CÚ PHÁP: Thêm N' cho Reason nếu cần, và đảm bảo dấu nháy
            string sql = "UPDATE Appointment SET " +
                         "PatientID = " + maBenhNhan + ", " +
                         "DoctorID = " + maBacSi + ", " +
                         "AppointmentDate = '" + lichHen + "', " +
                         "Reason = N'" + txtLyDo.Text.Trim() + "', " + // Nên thêm N' cho Reason
                         "Status = N'" + cbTrangThai.Text.Trim() + "' " +
                         "WHERE AppointmentID = " + maLichHen; // Sử dụng biến maLichHen

            int kq = dataProvider.execNonQuery(sql);
            if (kq > 0)
            {
                loadDgLichHen();
                MessageBox.Show("Sửa lịch hẹn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Sửa lịch hẹn không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xoá không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE from Appointment where AppointmentID = '" + maLichHen + "'";
                int kq = dataProvider.execNonQuery(sql);
                if (kq > 0)
                {
                    loadDgLichHen();
                    MessageBox.Show("Xoá lịch hẹn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Xoá lịch hẹn không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (string.IsNullOrEmpty(txtTim.Text))
            {
                loadDgLichHen();
            }
            else
            {
                string sql = "SELECT " +
                     "A.AppointmentID, " +
                     "P.FullName AS [Tên Bệnh Nhân], " +
                     "D.FullName AS [Tên Bác Sĩ], " +
                     "A.AppointmentDate AS [Ngày Hẹn], " +
                     "A.Reason AS [Lý Do], " +
                     "A.Status AS [Trạng Thái] " +
                     "FROM Appointment A " +
                     "JOIN Patient P ON A.PatientID = P.PatientID " +
                     "LEFT JOIN Doctor D ON A.DoctorID = D.DoctorID " +
                     "WHERE P.FullName LIKE N'%" + txtTim.Text + "%' " + // Tìm kiếm theo Tên Bệnh nhân
                     "OR A.Reason LIKE N'%" + txtTim.Text + "%' " +       // Hoặc theo Lý do
                     "OR D.FullName LIKE N'%" + txtTim.Text + "%' " +       // Hoặc theo Tên Bác sĩ (tùy chọn)
                     "ORDER BY A.AppointmentDate DESC";

                try
                {
                    dt = dataProvider.execQuery(sql);
                    dgLichHen.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    loadDgLichHen();
                }
            }
        }

        private void btnTaoHoSo_Click(object sender, EventArgs e)
        {
            if (maLichHen <= 0)
            {
                MessageBox.Show("Vui lòng chọn lịch hẹn muốn tạo hồ sơ khám.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                fFormHoSoBenhAn hoSoForm = new fFormHoSoBenhAn(maBenhNhan, maBacSi);
                hoSoForm.ShowDialog();
                loadDgLichHen(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form Hồ sơ Bệnh án: " + ex.Message);
            }
        }
    }
}
