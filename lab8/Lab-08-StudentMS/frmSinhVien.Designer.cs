namespace Lab_08_StudentMS
{
    partial class frmSinhVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvSinhvien = new DataGridView();
            label1 = new Label();
            txtMasv = new TextBox();
            txtHoten = new TextBox();
            label2 = new Label();
            txtDiachi = new TextBox();
            label3 = new Label();
            txtDienthoai = new TextBox();
            label4 = new Label();
            label5 = new Label();
            groupBox1 = new GroupBox();
            rdbNu = new RadioButton();
            rdbNam = new RadioButton();
            label6 = new Label();
            dateTimePicker1 = new DateTimePicker();
            cbbMakhoa = new ComboBox();
            bttThem = new Button();
            bttLuu = new Button();
            bttXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSinhvien).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSinhvien
            // 
            dgvSinhvien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhvien.Location = new Point(12, 404);
            dgvSinhvien.Name = "dgvSinhvien";
            dgvSinhvien.RowHeadersWidth = 82;
            dgvSinhvien.Size = new Size(1511, 411);
            dgvSinhvien.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 48);
            label1.Name = "label1";
            label1.Size = new Size(83, 32);
            label1.TabIndex = 1;
            label1.Text = "Mã SV";
            // 
            // txtMasv
            // 
            txtMasv.Location = new Point(142, 47);
            txtMasv.Name = "txtMasv";
            txtMasv.Size = new Size(386, 39);
            txtMasv.TabIndex = 2;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(142, 118);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(386, 39);
            txtHoten.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 123);
            label2.Name = "label2";
            label2.Size = new Size(87, 32);
            label2.TabIndex = 3;
            label2.Text = "Họ tên";
            // 
            // txtDiachi
            // 
            txtDiachi.Location = new Point(686, 37);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(309, 39);
            txtDiachi.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(567, 44);
            label3.Name = "label3";
            label3.Size = new Size(87, 32);
            label3.TabIndex = 5;
            label3.Text = "Địa chỉ";
            // 
            // txtDienthoai
            // 
            txtDienthoai.Location = new Point(686, 116);
            txtDienthoai.Name = "txtDienthoai";
            txtDienthoai.Size = new Size(309, 39);
            txtDienthoai.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(567, 123);
            label4.Name = "label4";
            label4.Size = new Size(78, 32);
            label4.TabIndex = 7;
            label4.Text = "Số ĐT";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(567, 207);
            label5.Name = "label5";
            label5.Size = new Size(68, 32);
            label5.TabIndex = 9;
            label5.Text = "Khoa";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbNu);
            groupBox1.Controls.Add(rdbNam);
            groupBox1.Location = new Point(30, 277);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 76);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // rdbNu
            // 
            rdbNu.AutoSize = true;
            rdbNu.Location = new Point(285, 34);
            rdbNu.Name = "rdbNu";
            rdbNu.Size = new Size(77, 36);
            rdbNu.TabIndex = 1;
            rdbNu.TabStop = true;
            rdbNu.Text = "Nữ";
            rdbNu.UseVisualStyleBackColor = true;
            rdbNu.CheckedChanged += rdbNu_CheckedChanged;
            // 
            // rdbNam
            // 
            rdbNam.AutoSize = true;
            rdbNam.Location = new Point(146, 34);
            rdbNam.Name = "rdbNam";
            rdbNam.Size = new Size(96, 36);
            rdbNam.TabIndex = 0;
            rdbNam.TabStop = true;
            rdbNam.Text = "Nam";
            rdbNam.UseVisualStyleBackColor = true;
            rdbNam.CheckedChanged += rdbNam_CheckedChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 214);
            label6.Name = "label6";
            label6.Size = new Size(121, 32);
            label6.TabIndex = 12;
            label6.Text = "Ngày sinh";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(142, 209);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(386, 39);
            dateTimePicker1.TabIndex = 13;
            // 
            // cbbMakhoa
            // 
            cbbMakhoa.FormattingEnabled = true;
            cbbMakhoa.Location = new Point(686, 201);
            cbbMakhoa.Name = "cbbMakhoa";
            cbbMakhoa.Size = new Size(309, 40);
            cbbMakhoa.TabIndex = 14;
            // 
            // bttThem
            // 
            bttThem.Location = new Point(448, 280);
            bttThem.Name = "bttThem";
            bttThem.Size = new Size(150, 67);
            bttThem.TabIndex = 15;
            bttThem.Text = "Thêm mới";
            bttThem.UseVisualStyleBackColor = true;
            bttThem.Click += bttThem_Click;
            // 
            // bttLuu
            // 
            bttLuu.Location = new Point(644, 280);
            bttLuu.Name = "bttLuu";
            bttLuu.Size = new Size(150, 67);
            bttLuu.TabIndex = 16;
            bttLuu.Text = "Lưu";
            bttLuu.UseVisualStyleBackColor = true;
            bttLuu.Click += bttLuu_Click;
            // 
            // bttXoa
            // 
            bttXoa.Location = new Point(845, 280);
            bttXoa.Name = "bttXoa";
            bttXoa.Size = new Size(150, 67);
            bttXoa.TabIndex = 17;
            bttXoa.Text = "Xóa";
            bttXoa.UseVisualStyleBackColor = true;
            bttXoa.Click += bttXoa_Click;
            // 
            // frmSinhVien
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1535, 827);
            Controls.Add(bttXoa);
            Controls.Add(bttLuu);
            Controls.Add(bttThem);
            Controls.Add(cbbMakhoa);
            Controls.Add(dateTimePicker1);
            Controls.Add(label6);
            Controls.Add(groupBox1);
            Controls.Add(label5);
            Controls.Add(txtDienthoai);
            Controls.Add(label4);
            Controls.Add(txtDiachi);
            Controls.Add(label3);
            Controls.Add(txtHoten);
            Controls.Add(label2);
            Controls.Add(txtMasv);
            Controls.Add(label1);
            Controls.Add(dgvSinhvien);
            Name = "frmSinhVien";
            Text = "frmSinhVien";
            Load += frmSinhVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhvien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSinhvien;
        private Label label1;
        private TextBox txtMasv;
        private TextBox txtHoten;
        private Label label2;
        private TextBox txtDiachi;
        private Label label3;
        private TextBox txtDienthoai;
        private Label label4;
        private Label label5;
        private GroupBox groupBox1;
        private RadioButton rdbNu;
        private RadioButton rdbNam;
        private Label label6;
        private DateTimePicker dateTimePicker1;
        private ComboBox cbbMakhoa;
        private Button bttThem;
        private Button bttLuu;
        private Button bttXoa;
    }
}