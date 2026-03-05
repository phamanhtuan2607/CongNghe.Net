namespace lab_07_DanhSachSinhVien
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
            btCapnhat = new Button();
            txtHoten = new TextBox();
            groupBox1 = new GroupBox();
            lstBandau = new ListBox();
            groupBox2 = new GroupBox();
            lstKetqua = new ListBox();
            btSangphai = new Button();
            btSangtrai = new Button();
            btTatcasangphai = new Button();
            btTatcasangtrai = new Button();
            btXoa = new Button();
            btKetthuc = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(303, 39);
            label1.Name = "label1";
            label1.Size = new Size(356, 40);
            label1.TabIndex = 0;
            label1.Text = "DANH SÁCH SINH VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 132);
            label2.Name = "label2";
            label2.Size = new Size(123, 32);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên:";
            // 
            // btCapnhat
            // 
            btCapnhat.Location = new Point(782, 118);
            btCapnhat.Name = "btCapnhat";
            btCapnhat.Size = new Size(159, 46);
            btCapnhat.TabIndex = 2;
            btCapnhat.Text = "Cập nhật";
            btCapnhat.UseVisualStyleBackColor = true;
            btCapnhat.Click += btCapnhat_Click;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(187, 127);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(565, 39);
            txtHoten.TabIndex = 3;
            txtHoten.KeyDown += txtHoten_KeyDown;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lstBandau);
            groupBox1.Location = new Point(26, 200);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(370, 435);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lớp A:";
            // 
            // lstBandau
            // 
            lstBandau.FormattingEnabled = true;
            lstBandau.Location = new Point(16, 38);
            lstBandau.Name = "lstBandau";
            lstBandau.Size = new Size(339, 388);
            lstBandau.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstKetqua);
            groupBox2.Location = new Point(616, 200);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(370, 435);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Lớp B:";
            // 
            // lstKetqua
            // 
            lstKetqua.FormattingEnabled = true;
            lstKetqua.Location = new Point(15, 41);
            lstKetqua.Name = "lstKetqua";
            lstKetqua.Size = new Size(339, 388);
            lstKetqua.TabIndex = 10;
            // 
            // btSangphai
            // 
            btSangphai.Location = new Point(413, 312);
            btSangphai.Name = "btSangphai";
            btSangphai.Size = new Size(82, 46);
            btSangphai.TabIndex = 6;
            btSangphai.Text = ">";
            btSangphai.UseVisualStyleBackColor = true;
            btSangphai.Click += btSangphai_Click;
            // 
            // btSangtrai
            // 
            btSangtrai.Location = new Point(528, 312);
            btSangtrai.Name = "btSangtrai";
            btSangtrai.Size = new Size(82, 46);
            btSangtrai.TabIndex = 7;
            btSangtrai.Text = "<";
            btSangtrai.UseVisualStyleBackColor = true;
            btSangtrai.Click += btSangtrai_Click;
            // 
            // btTatcasangphai
            // 
            btTatcasangphai.Location = new Point(413, 427);
            btTatcasangphai.Name = "btTatcasangphai";
            btTatcasangphai.Size = new Size(82, 46);
            btTatcasangphai.TabIndex = 8;
            btTatcasangphai.Text = ">>";
            btTatcasangphai.UseVisualStyleBackColor = true;
            btTatcasangphai.Click += btTatcasangphai_Click;
            // 
            // btTatcasangtrai
            // 
            btTatcasangtrai.Location = new Point(528, 427);
            btTatcasangtrai.Name = "btTatcasangtrai";
            btTatcasangtrai.Size = new Size(82, 46);
            btTatcasangtrai.TabIndex = 9;
            btTatcasangtrai.Text = "<<";
            btTatcasangtrai.UseVisualStyleBackColor = true;
            btTatcasangtrai.Click += btTatcasangtrai_Click;
            // 
            // btXoa
            // 
            btXoa.Location = new Point(129, 645);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(159, 46);
            btXoa.TabIndex = 10;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = true;
            btXoa.Click += btXoa_Click;
            // 
            // btKetthuc
            // 
            btKetthuc.Location = new Point(738, 645);
            btKetthuc.Name = "btKetthuc";
            btKetthuc.Size = new Size(159, 46);
            btKetthuc.TabIndex = 11;
            btKetthuc.Text = "Kết thúc";
            btKetthuc.UseVisualStyleBackColor = true;
            btKetthuc.Click += btKetthuc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(998, 703);
            Controls.Add(btKetthuc);
            Controls.Add(btXoa);
            Controls.Add(btTatcasangtrai);
            Controls.Add(btTatcasangphai);
            Controls.Add(btSangtrai);
            Controls.Add(btSangphai);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(txtHoten);
            Controls.Add(btCapnhat);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btCapnhat;
        private TextBox txtHoten;
        private GroupBox groupBox1;
        private ListBox lstBandau;
        private GroupBox groupBox2;
        private ListBox lstKetqua;
        private Button btSangphai;
        private Button btSangtrai;
        private Button btTatcasangphai;
        private Button btTatcasangtrai;
        private Button btXoa;
        private Button btKetthuc;
    }
}
