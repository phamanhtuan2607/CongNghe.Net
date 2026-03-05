namespace Lab_06_QuanLySinhVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool kiemTraMaSV(string ma)
        {
            for (int i = 0; i < lvDanhsach.Items.Count; i++)
            {
                if (lvDanhsach.Items[i].SubItems[1].Text == ma)
                    return false;
            }

            for (int i = 0; i < lvDachon.Items.Count; i++)
            {
                if (lvDachon.Items[i].SubItems[1].Text == ma)
                    return false;
            }
            return true;
        }

        private void tim(ListView lv, string text)
        {
            text = text.ToUpper();
            for (int i = 0; i < lv.Items.Count; i++)
            {
                string masv = lv.Items[i].SubItems[1].Text.ToUpper();
                string hoten = lv.Items[i].SubItems[2].Text.ToUpper();
                if (masv.Contains(text) || hoten.Contains(text))
                {
                    lv.Items[i].Selected = true;
                    lv.Items[i].EnsureVisible();
                    lv.Items[i].Focused = true;
                }
                else
                {
                    lv.Items[i].Selected = false;
                }
            }
        }
        private void btTimkiem_Click(object sender, EventArgs e)
        {
            thucHienTim();
        }
        private void thucHienTim()
        {
            tim(lvDanhsach, txtTim.Text.Trim());
            txtTim.SelectAll();
            txtTim.Focus();
        }
        private void btTimkiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Keys)e.KeyChar == Keys.Enter)
            {
                thucHienTim();
            }
        }


        private void btLuu_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" || txtHoten.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else if (kiemTraMaSV(txtMaSV.Text.Trim()) == false)
            {
                MessageBox.Show("Mã sinh viên đã tồn tại, vui lòng nhập lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.SelectAll();
                txtMaSV.Focus();
            }
            else
            {
                int stt = lvDanhsach.Items.Count + 1;

                ListViewItem li = new ListViewItem(stt.ToString());
                li.SubItems.Add(txtMaSV.Text.Trim());
                li.SubItems.Add(txtHoten.Text.Trim());

                lvDanhsach.Items.Add(li);

                txtMaSV.Text = "";
                txtHoten.Text = "";
                txtMaSV.Focus();
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (i < lvDanhsach.Items.Count)
            {
                if (lvDanhsach.Items[i].Selected == true)
                {
                    lvDanhsach.Items.RemoveAt(i);
                }
                else
                {
                    i++;
                }

                danhSoThuTu(lvDanhsach);
            }
        }

        private void danhSoThuTu(ListView lv)
        {
            for (int i = 0; i < lv.Items.Count; i++)
            {
                lv.Items[i].Text = (i + 1).ToString();
            }
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 5; i++)
            {
                ListViewItem li = new ListViewItem(i.ToString());
                li.SubItems.Add("SV" + i.ToString());
                li.SubItems.Add("Anh Tuan" + i);

                lvDanhsach.Items.Add(li);
            }
        }

        private void btSangphai_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (i < lvDanhsach.Items.Count)
            {
                if (lvDanhsach.Items[i].Selected == true)
                {
                    ListViewItem li = lvDanhsach.Items[i];
                    lvDanhsach.Items.RemoveAt(i);
                    lvDachon.Items.Add(li);
                }
                else
                {
                    i++;
                }

                danhSoThuTu(lvDanhsach);
            }
        }

        private void btSangtrai_Click(object sender, EventArgs e)
        {
            int i = 0;
            while (i < lvDachon.Items.Count)
            {
                if (lvDachon.Items[i].Selected == true)
                {
                    ListViewItem li = lvDachon.Items[i];
                    lvDachon.Items.RemoveAt(i);
                    lvDanhsach.Items.Add(li);
                }
                else
                {
                    i++;
                }

                danhSoThuTu(lvDachon);
            }
        }

        private void btTatcasangphai_Click(object sender, EventArgs e)
        {
            while (lvDanhsach.Items.Count > 0)
            {
                ListViewItem li = lvDanhsach.Items[0];
                lvDanhsach.Items.RemoveAt(0);
                lvDachon.Items.Add(li);
            }

            danhSoThuTu(lvDachon);

        }

        private void btTatcasangtrai_Click(object sender, EventArgs e)
        {
            while (lvDachon.Items.Count > 0)
            {
                ListViewItem li = lvDachon.Items[0];
                lvDachon.Items.RemoveAt(0);
                lvDanhsach.Items.Add(li);
            }
            danhSoThuTu(lvDachon);

        }
    }

}
