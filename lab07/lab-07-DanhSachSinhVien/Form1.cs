namespace lab_07_DanhSachSinhVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btCapnhat_Click(object sender, EventArgs e)
        {
            lstBandau.Items.Add(txtHoten.Text);
            txtHoten.Text = "";
            txtHoten.Focus();
        }

        private void btSangphai_Click(object sender, EventArgs e)
        {
            // Di chuyển các mục đã chọn từ lstBandau sang lstKetqua
            if (lstBandau.SelectedItems.Count > 0)
            {
                // Thêm vào lstKetqua
                foreach (var item in lstBandau.SelectedItems)
                {
                    lstKetqua.Items.Add(item.ToString());
                }

                // Xóa khỏi lstBandau (từ cuối lên đầu)
                for (int i = lstBandau.SelectedIndices.Count - 1; i >= 0; i--)
                {
                    lstBandau.Items.RemoveAt(lstBandau.SelectedIndices[i]);
                }
            }
        }

        private void btTatcasangphai_Click(object sender, EventArgs e)
        {
            // Di chuyển tất cả từ lstBandau sang lstKetqua
            foreach (var item in lstBandau.Items)
            {
                lstKetqua.Items.Add(item.ToString());
            }
            lstBandau.Items.Clear();
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            // Xóa các mục đã chọn trong lstKetqua
            for (int i = lstKetqua.SelectedIndices.Count - 1; i >= 0; i--)
            {
                lstKetqua.Items.RemoveAt(lstKetqua.SelectedIndices[i]);
            }

            // Xóa các mục đã chọn trong lstbandau
            for (int i = lstBandau.SelectedIndices.Count - 1; i >= 0; i--)
            {
                lstBandau.Items.RemoveAt(lstBandau.SelectedIndices[i]);
            }
        }

        private void btKetthuc_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát hay không?",
                                                  "Xác nhận thoát",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtHoten_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btCapnhat_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btSangtrai_Click(object sender, EventArgs e)
        {
            // Di chuyển các mục đã chọn từ lstKetqua về lstBandau
            if (lstKetqua.SelectedItems.Count > 0)
            {
                // Thêm vào lstBandau
                foreach (var item in lstKetqua.SelectedItems)
                {
                    lstBandau.Items.Add(item.ToString());
                }

                // Xóa khỏi lstKetqua (từ cuối lên đầu)
                for (int i = lstKetqua.SelectedIndices.Count - 1; i >= 0; i--)
                {
                    lstKetqua.Items.RemoveAt(lstKetqua.SelectedIndices[i]);
                }
            }
        }

        private void btTatcasangtrai_Click(object sender, EventArgs e)
        {
            // Di chuyển tất cả từ lstKetqua về lstBandau
            foreach (var item in lstKetqua.Items)
            {
                lstBandau.Items.Add(item.ToString());
            }
            lstKetqua.Items.Clear();
        }
    }
}
