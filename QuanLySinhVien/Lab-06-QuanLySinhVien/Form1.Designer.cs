namespace Lab_06_QuanLySinhVien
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
            label2 = new Label();
            txtMaSV = new TextBox();
            txtHoten = new TextBox();
            label3 = new Label();
            btTimkiem = new Button();
            btLuu = new Button();
            btXoa = new Button();
            btThoat = new Button();
            txtTim = new TextBox();
            label4 = new Label();
            btSangphai = new Button();
            btSangtrai = new Button();
            btTatcasangtrai = new Button();
            btTatcasangphai = new Button();
            lvDanhsach = new ListView();
            columSTT = new ColumnHeader();
            columnMasv = new ColumnHeader();
            columnHovaten = new ColumnHeader();
            lvDachon = new ListView();
            columnSTT2 = new ColumnHeader();
            columnMasv2 = new ColumnHeader();
            columnHovaten2 = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(56, 38);
            label1.Name = "label1";
            label1.Size = new Size(86, 32);
            label1.TabIndex = 0;
            label1.Text = "Mã SV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(217, 38);
            label2.Name = "label2";
            label2.Size = new Size(124, 32);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(31, 82);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(127, 39);
            txtMaSV.TabIndex = 2;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(198, 82);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(358, 39);
            txtHoten.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 171);
            label3.Name = "label3";
            label3.Size = new Size(228, 32);
            label3.TabIndex = 4;
            label3.Text = "Danh sách sinh viên";
            // 
            // btTimkiem
            // 
            btTimkiem.BackColor = SystemColors.ActiveCaption;
            btTimkiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btTimkiem.Location = new Point(284, 152);
            btTimkiem.Name = "btTimkiem";
            btTimkiem.Size = new Size(150, 59);
            btTimkiem.TabIndex = 5;
            btTimkiem.Text = "Tìm kiếm";
            btTimkiem.UseVisualStyleBackColor = false;
            btTimkiem.Click += btTimkiem_Click;
            btTimkiem.KeyPress += btTimkiem_KeyPress;
            // 
            // btLuu
            // 
            btLuu.BackColor = Color.RosyBrown;
            btLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btLuu.Location = new Point(592, 70);
            btLuu.Name = "btLuu";
            btLuu.Size = new Size(150, 58);
            btLuu.TabIndex = 6;
            btLuu.Text = "Thêm";
            btLuu.UseVisualStyleBackColor = false;
            btLuu.Click += btLuu_Click;
            // 
            // btXoa
            // 
            btXoa.BackColor = Color.Yellow;
            btXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btXoa.Location = new Point(778, 70);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(150, 58);
            btXoa.TabIndex = 7;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = false;
            btXoa.Click += btXoa_Click;
            // 
            // btThoat
            // 
            btThoat.BackColor = Color.Fuchsia;
            btThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btThoat.Location = new Point(965, 70);
            btThoat.Name = "btThoat";
            btThoat.Size = new Size(150, 58);
            btThoat.TabIndex = 8;
            btThoat.Text = "Thoát";
            btThoat.UseVisualStyleBackColor = false;
            btThoat.Click += btThoat_Click;
            // 
            // txtTim
            // 
            txtTim.Location = new Point(453, 172);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(386, 39);
            txtTim.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(897, 179);
            label4.Name = "label4";
            label4.Size = new Size(218, 32);
            label4.TabIndex = 10;
            label4.Text = "Danh sách đã chọn";
            // 
            // btSangphai
            // 
            btSangphai.Location = new Point(495, 275);
            btSangphai.Name = "btSangphai";
            btSangphai.Size = new Size(150, 46);
            btSangphai.TabIndex = 12;
            btSangphai.Text = ">";
            btSangphai.UseVisualStyleBackColor = true;
            btSangphai.Click += btSangphai_Click;
            // 
            // btSangtrai
            // 
            btSangtrai.Location = new Point(495, 366);
            btSangtrai.Name = "btSangtrai";
            btSangtrai.Size = new Size(150, 46);
            btSangtrai.TabIndex = 13;
            btSangtrai.Text = "<";
            btSangtrai.UseVisualStyleBackColor = true;
            btSangtrai.Click += btSangtrai_Click;
            // 
            // btTatcasangtrai
            // 
            btTatcasangtrai.Location = new Point(495, 600);
            btTatcasangtrai.Name = "btTatcasangtrai";
            btTatcasangtrai.Size = new Size(150, 46);
            btTatcasangtrai.TabIndex = 15;
            btTatcasangtrai.Text = "<<";
            btTatcasangtrai.UseVisualStyleBackColor = true;
            btTatcasangtrai.Click += btTatcasangtrai_Click;
            // 
            // btTatcasangphai
            // 
            btTatcasangphai.Location = new Point(495, 509);
            btTatcasangphai.Name = "btTatcasangphai";
            btTatcasangphai.Size = new Size(150, 46);
            btTatcasangphai.TabIndex = 14;
            btTatcasangphai.Text = ">>";
            btTatcasangphai.UseVisualStyleBackColor = true;
            btTatcasangphai.Click += btTatcasangphai_Click;
            // 
            // lvDanhsach
            // 
            lvDanhsach.Columns.AddRange(new ColumnHeader[] { columSTT, columnMasv, columnHovaten });
            lvDanhsach.Location = new Point(31, 247);
            lvDanhsach.Name = "lvDanhsach";
            lvDanhsach.Size = new Size(443, 410);
            lvDanhsach.TabIndex = 17;
            lvDanhsach.UseCompatibleStateImageBehavior = false;
            lvDanhsach.View = View.Details;
            // 
            // columSTT
            // 
            columSTT.Text = "STT";
            // 
            // columnMasv
            // 
            columnMasv.Text = "Mã SV";
            columnMasv.Width = 100;
            // 
            // columnHovaten
            // 
            columnHovaten.Text = "Họ và tên";
            columnHovaten.Width = 200;
            // 
            // lvDachon
            // 
            lvDachon.Columns.AddRange(new ColumnHeader[] { columnSTT2, columnMasv2, columnHovaten2 });
            lvDachon.Location = new Point(691, 247);
            lvDachon.Name = "lvDachon";
            lvDachon.Size = new Size(442, 410);
            lvDachon.TabIndex = 18;
            lvDachon.UseCompatibleStateImageBehavior = false;
            lvDachon.View = View.Details;
            // 
            // columnSTT2
            // 
            columnSTT2.Text = "STT";
            // 
            // columnMasv2
            // 
            columnMasv2.Text = "Mã SV";
            columnMasv2.Width = 100;
            // 
            // columnHovaten2
            // 
            columnHovaten2.Text = "Họ và tên";
            columnHovaten2.Width = 200;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1145, 668);
            Controls.Add(lvDachon);
            Controls.Add(lvDanhsach);
            Controls.Add(btTatcasangtrai);
            Controls.Add(btTatcasangphai);
            Controls.Add(btSangtrai);
            Controls.Add(btSangphai);
            Controls.Add(label4);
            Controls.Add(txtTim);
            Controls.Add(btThoat);
            Controls.Add(btXoa);
            Controls.Add(btLuu);
            Controls.Add(btTimkiem);
            Controls.Add(label3);
            Controls.Add(txtHoten);
            Controls.Add(txtMaSV);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Quản lý sinh viên";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtMaSV;
        private TextBox txtHoten;
        private Label label3;
        private Button btTimkiem;
        private Button btLuu;
        private Button btXoa;
        private Button btThoat;
        private TextBox txtTim;
        private Label label4;
        private Button btSangphai;
        private Button btSangtrai;
        private Button btTatcasangtrai;
        private Button btTatcasangphai;
        private ListView lvDanhsach;
        private ColumnHeader columSTT;
        private ColumnHeader columnMasv;
        private ColumnHeader columnHovaten;
        private ListView lvDachon;
        private ColumnHeader columnSTT2;
        private ColumnHeader columnMasv2;
        private ColumnHeader columnHovaten2;
    }
}
