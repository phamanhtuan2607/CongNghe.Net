namespace Lab_07_QuanLyNhanVienSuDungListView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 6; i++)
            {
                ListViewItem item = new ListViewItem();
                item.Text = "Anh Tuấn " + i.ToString();
                item.SubItems.Add("29/01/2026 ");
                item.SubItems.Add("Địa chỉ " + i.ToString());
                item.SubItems.Add("0123456789" + i.ToString());
                lvDanhsach.Items.Add(item);
            }
        }
        
        private void btThem_Click(object sender, EventArgs e)
        {
            if (tbHoten.Text.Trim().Length > 0)
            {
                ListViewItem item = new ListViewItem();
                item.Text = tbHoten.Text;
                item.SubItems.Add(txtNgaysinh.Value.ToString("dd/MM/yyyy"));
                item.SubItems.Add(tbDiachi.Text);
                item.SubItems.Add(tbDienthoai.Text);
                lvDanhsach.Items.Add(item);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chonMotDong(object sender, EventArgs e)
        {
            if (lvDanhsach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDanhsach.SelectedItems[0];
                tbHoten.Text = item.SubItems[0].Text;
                txtNgaysinh.Value = DateTime.Parse(item.SubItems[1].Text);
                tbDiachi.Text = item.SubItems[2].Text;
                tbDienthoai.Text = item.SubItems[3].Text;
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhsach.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    lvDanhsach.Items.Remove(lvDanhsach.SelectedItems[0]);
                    //Xóa dữ liệu form
                    tbHoten.Clear();
                    tbDiachi.Clear();
                    tbDienthoai.Clear();
                    txtNgaysinh.Value = DateTime.Now;
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            if (lvDanhsach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDanhsach.SelectedItems[0];
                item.SubItems[0].Text = tbHoten.Text;
                item.SubItems[1].Text = txtNgaysinh.Value.ToString("dd/MM/yyyy");
                item.SubItems[2].Text = tbDiachi.Text;
                item.SubItems[3].Text = tbDienthoai.Text;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
