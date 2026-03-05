using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace Lab_08_StudentMS
{

    public partial class frmMonHoc : Form
    {
        SqlConnection conn = new SqlConnection(
            @"Data Source=AnhTuan\SQLEXPRESS;
              Database=StudentDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;
              Encrypt=False"
        );
        SqlDataAdapter da = new SqlDataAdapter();
        DataTable dtMonHoc = new DataTable();
        BindingSource bs = new BindingSource();
        public frmMonHoc()
        {
            InitializeComponent();
        }

        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu Môn học
                da = new SqlDataAdapter("SELECT * FROM Mon", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Fill(dtMonHoc);

                // 2. BindingSource
                bs.DataSource = dtMonHoc;
                dgvMonHoc.DataSource = bs;

                // 3. Binding dữ liệu
                txtMaMH.DataBindings.Clear();
                txtTenMH.DataBindings.Clear();
                txtSoTiet.DataBindings.Clear();

                txtMaMH.DataBindings.Add("Text", bs, "MaMH", true);
                txtTenMH.DataBindings.Add("Text", bs, "TenMH", true);
                txtSoTiet.DataBindings.Add("Text", bs, "SoTiet", true);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }


        private void bttXoa_Click(object sender, EventArgs e)
        {
            if (bs.Current == null) return;

            DataRowView row = (DataRowView)bs.Current;

            // Nếu là dòng mới chưa lưu → chỉ hủy
            if (row.IsNew)
            {
                bs.CancelEdit();
                return;
            }

            string tenMH = row["TenMH"].ToString();

            DialogResult rs = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa môn học {tenMH} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rs == DialogResult.Yes)
            {
                try
                {
                    bs.RemoveCurrent();

                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dtMonHoc);

                    MessageBox.Show("Đã xóa môn học!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa môn học:\n" + ex.Message);

                    dtMonHoc.Clear();
                    da.Fill(dtMonHoc);
                }
            }
        }

        private void bttThem_Click(object sender, EventArgs e)
        {
            bs.AddNew();

            // KHÔNG gán giá trị mặc định cho SoTiet
            bs.ResetCurrentItem();

            txtMaMH.Focus();
        }

        private void bttLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Xác nhận dữ liệu từ các TextBox đã nạp vào dòng hiện tại của DataTable
                this.Validate();
                bs.EndEdit();

                // Tự động sinh lệnh INSERT / UPDATE
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                // Đẩy dữ liệu xuống SQL (BẢNG MÔN HỌC)
                da.Update(dtMonHoc);

                MessageBox.Show("Đã lưu dữ liệu môn học thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message);

                // Nạp lại dữ liệu để xóa các dòng lỗi trên giao diện
                dtMonHoc.Clear();
                da.Fill(dtMonHoc);
            }
        }

    }
}
