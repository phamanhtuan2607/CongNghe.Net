namespace lab_05_Quan_ly_tinh_tien_phong_kham_rang
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void GetPay()
        {

            // 1. Kiểm tra tên khách hàng
            if (string.IsNullOrWhiteSpace(txtTenKhachHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenKhachHang.Focus();
                return;
            }

            // 2. Tính tiền dịch vụ
            double total = 0;

            if (chkCaoVoi.Checked) total += 100000;
            if (chkTayTrang.Checked) total += 1100000;
            if (chkChupHinh.Checked) total += 300000;

            total += ((double)numericUpDown1.Value * 800000);

            txtTongTien.Text = total.ToString("N0") + " đ";


        }

        private void btnTinhTong_Click(object sender, EventArgs e)
        {
            GetPay();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if ((MessageBox.Show("Bạn có muốn thoát?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes))
            {
                this.Close();
            }
        }

        private void txtTongTien_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string info = txtTenKhachHang.Text + " - " + txtTongTien.Text;
            listBox1.Items.Add(info);
        }

        private void btnXoaKhach_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                // Hiển thị hộp thoại xác nhận trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Khởi tạo hộp thoại lưu file
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"; // Chỉ lọc file văn bản 
                saveFileDialog.Title = "Chọn nơi lưu danh sách khách hàng";
                saveFileDialog.DefaultExt = "txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string FileName = saveFileDialog.FileName;
                    // Khởi tạo StreamWriter để ghi vào tệp "database.txt"
                    // Tệp này sẽ nằm cùng thư mục với file chạy (.exe) của bạn
                    using (StreamWriter writer = new StreamWriter(FileName))
                    {
                        foreach (var item in listBox1.Items)
                        {
                            writer.WriteLine(item.ToString());
                        }
                    }
                    MessageBox.Show("Đã lưu danh sách vào tệp thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tệp: " + ex.Message);
            }
        }

        private void btnTai_Click(object sender, EventArgs e)
        {
            // Khởi tạo hộp thoại mở file
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"; // Bộ lọc định dạng file 
            openFileDialog.Title = "Chọn tệp dữ liệu khách hàng để tải";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    listBox1.Items.Clear(); // Xóa danh sách hiện tại trước khi tải mới [cite: 435]

                    using (StreamReader reader = new StreamReader(openFileDialog.FileName))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            listBox1.Items.Add(line); // Nạp từng dòng vào ListBox [cite: 435]
                        }
                    }
                    MessageBox.Show("Đã tải dữ liệu từ tệp lên danh sách!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đọc tệp: " + ex.Message);
                }
            }
        }
    }
}
