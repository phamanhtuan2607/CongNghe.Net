namespace lab_05_Quan_ly_tinh_tien_phong_kham_rang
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
            groupBox1 = new GroupBox();
            btnThoat = new Button();
            btnThem = new Button();
            label7 = new Label();
            txtTongTien = new TextBox();
            btnTinhTong = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            numericUpDown1 = new NumericUpDown();
            label2 = new Label();
            chkChupHinh = new CheckBox();
            chkTayTrang = new CheckBox();
            chkCaoVoi = new CheckBox();
            txtTenKhachHang = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnXoaKhach = new Button();
            btnTai = new Button();
            btnLuu = new Button();
            listBox1 = new ListBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtTongTien);
            groupBox1.Controls.Add(btnTinhTong);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(chkChupHinh);
            groupBox1.Controls.Add(chkTayTrang);
            groupBox1.Controls.Add(chkCaoVoi);
            groupBox1.Controls.Add(txtTenKhachHang);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(592, 580);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Quản lý thanh toán";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(96, 514);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(351, 60);
            btnThoat.TabIndex = 16;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.ActiveCaption;
            btnThem.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(273, 434);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(261, 60);
            btnThem.TabIndex = 15;
            btnThem.Text = "Thêm vào danh sách";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 383);
            label7.Name = "label7";
            label7.Size = new Size(117, 32);
            label7.TabIndex = 14;
            label7.Text = "Tổng tiền";
            // 
            // txtTongTien
            // 
            txtTongTien.BackColor = SystemColors.Info;
            txtTongTien.Location = new Point(164, 376);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(379, 39);
            txtTongTien.TabIndex = 13;
            txtTongTien.TextAlign = HorizontalAlignment.Center;
            txtTongTien.TextChanged += txtTongTien_TextChanged;
            // 
            // btnTinhTong
            // 
            btnTinhTong.BackColor = Color.Red;
            btnTinhTong.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTinhTong.ForeColor = Color.White;
            btnTinhTong.Location = new Point(18, 434);
            btnTinhTong.Name = "btnTinhTong";
            btnTinhTong.Size = new Size(223, 60);
            btnTinhTong.TabIndex = 11;
            btnTinhTong.Text = "Tính tổng tiền";
            btnTinhTong.UseVisualStyleBackColor = false;
            btnTinhTong.Click += btnTinhTong_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(393, 314);
            label6.Name = "label6";
            label6.Size = new Size(105, 32);
            label6.TabIndex = 10;
            label6.Text = "80.000 đ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(380, 256);
            label5.Name = "label5";
            label5.Size = new Size(118, 32);
            label5.TabIndex = 9;
            label5.Text = "300.000 đ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(362, 197);
            label4.Name = "label4";
            label4.Size = new Size(136, 32);
            label4.TabIndex = 8;
            label4.Text = "1.100.000 đ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(380, 139);
            label3.Name = "label3";
            label3.Size = new Size(118, 32);
            label3.TabIndex = 7;
            label3.Text = "100.000 đ";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(164, 307);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(89, 39);
            numericUpDown1.TabIndex = 6;
            numericUpDown1.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 314);
            label2.Name = "label2";
            label2.Size = new Size(121, 32);
            label2.TabIndex = 5;
            label2.Text = "Trám răng";
            // 
            // chkChupHinh
            // 
            chkChupHinh.AutoSize = true;
            chkChupHinh.Location = new Point(18, 256);
            chkChupHinh.Name = "chkChupHinh";
            chkChupHinh.Size = new Size(213, 36);
            chkChupHinh.TabIndex = 4;
            chkChupHinh.Text = "Chụp hình răng";
            chkChupHinh.UseVisualStyleBackColor = true;
            // 
            // chkTayTrang
            // 
            chkTayTrang.AutoSize = true;
            chkTayTrang.Location = new Point(18, 197);
            chkTayTrang.Name = "chkTayTrang";
            chkTayTrang.Size = new Size(201, 36);
            chkTayTrang.TabIndex = 3;
            chkTayTrang.Text = "Tẩy trắng răng";
            chkTayTrang.UseVisualStyleBackColor = true;
            // 
            // chkCaoVoi
            // 
            chkCaoVoi.AutoSize = true;
            chkCaoVoi.Location = new Point(18, 138);
            chkCaoVoi.Name = "chkCaoVoi";
            chkCaoVoi.Size = new Size(126, 36);
            chkCaoVoi.TabIndex = 2;
            chkCaoVoi.Text = "Cạo vôi";
            chkCaoVoi.UseVisualStyleBackColor = true;
            // 
            // txtTenKhachHang
            // 
            txtTenKhachHang.Location = new Point(207, 56);
            txtTenKhachHang.Name = "txtTenKhachHang";
            txtTenKhachHang.Size = new Size(379, 39);
            txtTenKhachHang.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 63);
            label1.Name = "label1";
            label1.Size = new Size(183, 32);
            label1.TabIndex = 0;
            label1.Text = "Tên khách hàng";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXoaKhach);
            groupBox2.Controls.Add(btnTai);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(listBox1);
            groupBox2.Location = new Point(623, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(642, 580);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách";
            // 
            // btnXoaKhach
            // 
            btnXoaKhach.ForeColor = Color.Black;
            btnXoaKhach.Location = new Point(21, 497);
            btnXoaKhach.Name = "btnXoaKhach";
            btnXoaKhach.Size = new Size(236, 60);
            btnXoaKhach.TabIndex = 14;
            btnXoaKhach.Text = "Xóa khách hàng\r\n";
            btnXoaKhach.UseVisualStyleBackColor = true;
            btnXoaKhach.Click += btnXoaKhach_Click;
            // 
            // btnTai
            // 
            btnTai.Location = new Point(466, 497);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(159, 60);
            btnTai.TabIndex = 13;
            btnTai.Text = "Tải File";
            btnTai.UseVisualStyleBackColor = true;
            btnTai.Click += btnTai_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(281, 497);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(159, 60);
            btnLuu.TabIndex = 12;
            btnLuu.Text = "Lưu File";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(21, 56);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(604, 388);
            listBox1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1303, 607);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private NumericUpDown numericUpDown1;
        private Label label2;
        private CheckBox chkChupHinh;
        private CheckBox chkTayTrang;
        private CheckBox chkCaoVoi;
        private TextBox txtTenKhachHang;
        private Button btnTinhTong;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private GroupBox groupBox2;
        private ListBox listBox1;
        private Button btnThoat;
        private Button btnThem;
        private Label label7;
        private TextBox txtTongTien;
        private Button btnTai;
        private Button btnLuu;
        private Button btnXoaKhach;
    }
}
