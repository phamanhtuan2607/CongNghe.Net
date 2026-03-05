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
    public partial class frmDanhMucKhoa : Form
    {
        SqlConnection conn = new SqlConnection(
           @"Data Source=AnhTuan\SQLEXPRESS;
              Database=StudentDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;
              Encrypt=False"
       );

        SqlDataAdapter da = new SqlDataAdapter();
        DataTable dtKhoa = new DataTable();
        BindingSource bs = new BindingSource();
        public frmDanhMucKhoa()
        {
            InitializeComponent();
        }

        private void frmDanhMucKhoa_Load(object sender, EventArgs e)
        {
            try
            {
                // --- BƯỚC 1: Lấy dữ liệu Khoa ---
                da = new SqlDataAdapter("SELECT * FROM Khoa", conn);

                // Tự sinh Insert / Update / Delete
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                da.Fill(dtKhoa);

                // --- BƯỚC 2: BindingSource ---
                bs.DataSource = dtKhoa;
                dgvKhoa.DataSource = bs;

                // --- BƯỚC 3: Binding dữ liệu ---
                txtMaKhoa.DataBindings.Clear();
                txtTenKhoa.DataBindings.Clear();

                txtMaKhoa.DataBindings.Add("Text", bs, "MaKhoa", true);
                txtTenKhoa.DataBindings.Add("Text", bs, "TenKhoa", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void bttThem_Click(object sender, EventArgs e)
        {
            bs.AddNew();
            bs.ResetCurrentItem();
            txtMaKhoa.Focus();
        }

        private void bttLuu_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                bs.EndEdit();

                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Update(dtKhoa);

                MessageBox.Show("Lưu danh mục khoa thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message);

                dtKhoa.Clear();
                da.Fill(dtKhoa);
            }
        }

        private void bttXoa_Click(object sender, EventArgs e)
        {
            if (bs.Current == null) return;

            DataRowView currentRow = (DataRowView)bs.Current;
            string tenKhoa = currentRow["TenKhoa"].ToString();

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khoa {tenKhoa} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    bs.RemoveCurrent();

                    SqlCommandBuilder builder = new SqlCommandBuilder(da);
                    da.Update(dtKhoa);

                    MessageBox.Show("Đã xóa khoa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa khoa: " + ex.Message);

                    dtKhoa.Clear();
                    da.Fill(dtKhoa);
                }
            }
        }
    }
}
