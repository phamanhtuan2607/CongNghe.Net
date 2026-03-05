namespace Lab_07_QuanLyNhanVienSuDungListView
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            tbDiachi = new TextBox();
            tbDienthoai = new TextBox();
            tbHoten = new TextBox();
            txtNgaysinh = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btThem = new Button();
            btXoa = new Button();
            btSua = new Button();
            btThoat = new Button();
            groupBox2 = new GroupBox();
            lvDanhsach = new ListView();
            columnHoTen = new ColumnHeader();
            columnNgaySinh = new ColumnHeader();
            columnDiaChi = new ColumnHeader();
            columnDienThoai = new ColumnHeader();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(178, 44);
            label1.Name = "label1";
            label1.Size = new Size(444, 50);
            label1.TabIndex = 0;
            label1.Text = "DANH MỤC NHÂN VIÊN";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbDiachi);
            groupBox1.Controls.Add(tbDienthoai);
            groupBox1.Controls.Add(tbHoten);
            groupBox1.Controls.Add(txtNgaysinh);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(27, 129);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1202, 181);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin chi tiết";
            // 
            // tbDiachi
            // 
            tbDiachi.Location = new Point(772, 124);
            tbDiachi.Name = "tbDiachi";
            tbDiachi.Size = new Size(400, 39);
            tbDiachi.TabIndex = 7;
            // 
            // tbDienthoai
            // 
            tbDienthoai.Location = new Point(772, 62);
            tbDienthoai.Name = "tbDienthoai";
            tbDienthoai.Size = new Size(400, 39);
            tbDienthoai.TabIndex = 6;
            // 
            // tbHoten
            // 
            tbHoten.Location = new Point(206, 62);
            tbHoten.Name = "tbHoten";
            tbHoten.Size = new Size(400, 39);
            tbHoten.TabIndex = 5;
            // 
            // txtNgaysinh
            // 
            txtNgaysinh.CustomFormat = "dd/MM/yyyy";
            txtNgaysinh.Format = DateTimePickerFormat.Custom;
            txtNgaysinh.Location = new Point(206, 120);
            txtNgaysinh.Name = "txtNgaysinh";
            txtNgaysinh.Size = new Size(400, 39);
            txtNgaysinh.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(635, 127);
            label5.Name = "label5";
            label5.Size = new Size(87, 32);
            label5.TabIndex = 3;
            label5.Text = "Địa chỉ";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(635, 69);
            label4.Name = "label4";
            label4.Size = new Size(125, 32);
            label4.TabIndex = 2;
            label4.Text = "Điện thoại";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 127);
            label3.Name = "label3";
            label3.Size = new Size(121, 32);
            label3.TabIndex = 1;
            label3.Text = "Ngày sinh";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 69);
            label2.Name = "label2";
            label2.Size = new Size(87, 32);
            label2.TabIndex = 0;
            label2.Text = "Họ tên";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btThem
            // 
            btThem.Location = new Point(660, 347);
            btThem.Name = "btThem";
            btThem.Size = new Size(118, 56);
            btThem.TabIndex = 2;
            btThem.Text = "Thêm";
            btThem.UseVisualStyleBackColor = true;
            btThem.Click += btThem_Click;
            // 
            // btXoa
            // 
            btXoa.Location = new Point(808, 347);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(118, 56);
            btXoa.TabIndex = 3;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = true;
            btXoa.Click += btXoa_Click;
            // 
            // btSua
            // 
            btSua.Location = new Point(964, 347);
            btSua.Name = "btSua";
            btSua.Size = new Size(118, 56);
            btSua.TabIndex = 4;
            btSua.Text = "Sửa";
            btSua.UseVisualStyleBackColor = true;
            btSua.Click += btSua_Click;
            // 
            // btThoat
            // 
            btThoat.Location = new Point(1111, 347);
            btThoat.Name = "btThoat";
            btThoat.Size = new Size(118, 56);
            btThoat.TabIndex = 5;
            btThoat.Text = "Thoát";
            btThoat.UseVisualStyleBackColor = true;
            btThoat.Click += btThoat_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lvDanhsach);
            groupBox2.Location = new Point(27, 409);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1216, 445);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // lvDanhsach
            // 
            lvDanhsach.Columns.AddRange(new ColumnHeader[] { columnHoTen, columnNgaySinh, columnDiaChi, columnDienThoai });
            lvDanhsach.FullRowSelect = true;
            lvDanhsach.GridLines = true;
            lvDanhsach.Location = new Point(15, 56);
            lvDanhsach.Name = "lvDanhsach";
            lvDanhsach.Size = new Size(1196, 369);
            lvDanhsach.TabIndex = 0;
            lvDanhsach.UseCompatibleStateImageBehavior = false;
            lvDanhsach.View = View.Details;
            lvDanhsach.SelectedIndexChanged += chonMotDong;
            // 
            // columnHoTen
            // 
            columnHoTen.Text = "Họ tên";
            columnHoTen.Width = 250;
            // 
            // columnNgaySinh
            // 
            columnNgaySinh.Text = "Ngày sinh";
            columnNgaySinh.TextAlign = HorizontalAlignment.Center;
            columnNgaySinh.Width = 300;
            // 
            // columnDiaChi
            // 
            columnDiaChi.Text = "Địa chỉ";
            columnDiaChi.TextAlign = HorizontalAlignment.Center;
            columnDiaChi.Width = 400;
            // 
            // columnDienThoai
            // 
            columnDienThoai.Text = "Điện thoại";
            columnDienThoai.TextAlign = HorizontalAlignment.Center;
            columnDienThoai.Width = 240;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1271, 866);
            Controls.Add(groupBox2);
            Controls.Add(btThoat);
            Controls.Add(btSua);
            Controls.Add(btXoa);
            Controls.Add(btThem);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Quản lý nhân viên";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox tbDiachi;
        private TextBox tbDienthoai;
        private TextBox tbHoten;
        private DateTimePicker txtNgaysinh;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btThem;
        private Button btXoa;
        private Button btSua;
        private Button btThoat;
        private GroupBox groupBox2;
        private ListView lvDanhsach;
        private ColumnHeader columnHoTen;
        private ColumnHeader columnNgaySinh;
        private ColumnHeader columnDiaChi;
        private ColumnHeader columnDienThoai;
    }
}
