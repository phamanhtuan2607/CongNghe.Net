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
    public partial class frmKetQua : Form
    {
        SqlConnection conn = new SqlConnection(
      @"Data Source=AnhTuan\SQLEXPRESS;
      Database=StudentDB;
      Trusted_Connection=True;
      TrustServerCertificate=True;
      Encrypt=False");

        SqlDataAdapter daKetQua = new SqlDataAdapter();
        SqlDataAdapter daMon = new SqlDataAdapter();

        DataTable dtKetQua = new DataTable();
        DataTable dtMon = new DataTable();

        BindingSource bs = new BindingSource();
        public frmKetQua()
        {
            InitializeComponent();
        }

        private void frmKetQua_Load(object sender, EventArgs e)
        {
            try
            {
                // 1️ Load danh sách Mã môn học → ComboBox
                daMon = new SqlDataAdapter("SELECT MaMH FROM Mon", conn);
                daMon.Fill(dtMon);

                cbbMaMH.DataSource = dtMon;
                cbbMaMH.DisplayMember = "MaMH";
                cbbMaMH.ValueMember = "MaMH";

                // 2️ Load bảng Kết quả
                daKetQua = new SqlDataAdapter("SELECT * FROM KetQua", conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(daKetQua);
                daKetQua.Fill(dtKetQua);

                bs.DataSource = dtKetQua;
                dgvKetQua.DataSource = bs;

                // 3️ Binding
                txtMaSV.DataBindings.Add("Text", bs, "MaSo", true);
                txtDiem.DataBindings.Add("Text", bs, "Diem", true);

                cbbMaMH.DataBindings.Add(
                    "SelectedValue",
                    bs,
                    "MaMH",
                    true,
                    DataSourceUpdateMode.OnPropertyChanged
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void bttThem_Click(object sender, EventArgs e)
        {
            bs.AddNew();

            // Đưa con trỏ về ô nhập đầu tiên
            txtMaSV.Clear();
            txtDiem.Clear();
            txtMaSV.Focus();
        }

        private void bttLuu_Click(object sender, EventArgs e)
        {
            // 1️ Kiểm tra mã SV
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Mã sinh viên không được để trống!");
                txtMaSV.Focus();
                return;
            }

            // 2️ Kiểm tra điểm
            if (!double.TryParse(txtDiem.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                txtDiem.Focus();
                return;
            }

            try
            {
                // 3️ Xác nhận dữ liệu từ control → DataTable
                this.Validate();
                bs.EndEdit();

                // 4️ Tự sinh INSERT / UPDATE
                SqlCommandBuilder builder = new SqlCommandBuilder(daKetQua);

                // 5️ Lưu xuống database
                daKetQua.Update(dtKetQua);

                MessageBox.Show("Đã lưu kết quả thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CSDL:\n" + ex.Message);

                // Nạp lại dữ liệu để đồng bộ
                dtKetQua.Clear();
                daKetQua.Fill(dtKetQua);
            }
        }

        private void bttXoa_Click(object sender, EventArgs e)
        {
            if (bs.Current == null) return;

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa kết quả này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rs == DialogResult.Yes)
            {
                try
                {
                    // Xóa dòng hiện tại
                    bs.RemoveCurrent();

                    // Cập nhật xuống SQL
                    SqlCommandBuilder builder = new SqlCommandBuilder(daKetQua);
                    daKetQua.Update(dtKetQua);

                    MessageBox.Show("Đã xóa kết quả!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa:\n" + ex.Message);

                    dtKetQua.Clear();
                    daKetQua.Fill(dtKetQua);
                }
            }
        }
    }
}
