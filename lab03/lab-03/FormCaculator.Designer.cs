namespace lab_03
{
    partial class FormCaculator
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
            label3 = new Label();
            label4 = new Label();
            txtSon = new TextBox();
            txtSom = new TextBox();
            txtKetqua = new TextBox();
            btTru = new Button();
            btCong = new Button();
            btNhan = new Button();
            btChia = new Button();
            btXoa = new Button();
            btThoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(68, 9);
            label1.Name = "label1";
            label1.Size = new Size(690, 65);
            label1.TabIndex = 0;
            label1.Text = "THỰC HIỆN CÁC PHÉP TÍNH";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(64, 111);
            label2.Name = "label2";
            label2.Size = new Size(73, 40);
            label2.TabIndex = 1;
            label2.Text = "Số n";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(64, 187);
            label3.Name = "label3";
            label3.Size = new Size(82, 40);
            label3.TabIndex = 2;
            label3.Text = "Số m";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(64, 262);
            label4.Name = "label4";
            label4.Size = new Size(115, 40);
            label4.TabIndex = 3;
            label4.Text = "Kết quả";
            // 
            // txtSon
            // 
            txtSon.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSon.Location = new Point(227, 116);
            txtSon.Name = "txtSon";
            txtSon.Size = new Size(400, 43);
            txtSon.TabIndex = 4;
            txtSon.TextAlign = HorizontalAlignment.Right;
            // 
            // txtSom
            // 
            txtSom.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSom.Location = new Point(227, 186);
            txtSom.Name = "txtSom";
            txtSom.Size = new Size(400, 43);
            txtSom.TabIndex = 5;
            txtSom.TextAlign = HorizontalAlignment.Right;
            // 
            // txtKetqua
            // 
            txtKetqua.BackColor = SystemColors.Info;
            txtKetqua.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKetqua.Location = new Point(227, 261);
            txtKetqua.Name = "txtKetqua";
            txtKetqua.ReadOnly = true;
            txtKetqua.Size = new Size(400, 43);
            txtKetqua.TabIndex = 6;
            txtKetqua.TextAlign = HorizontalAlignment.Right;
            // 
            // btTru
            // 
            btTru.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btTru.Location = new Point(162, 375);
            btTru.Name = "btTru";
            btTru.Size = new Size(77, 47);
            btTru.TabIndex = 7;
            btTru.Text = "-";
            btTru.UseVisualStyleBackColor = true;
            btTru.Click += btTru_Click;
            // 
            // btCong
            // 
            btCong.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btCong.Location = new Point(40, 375);
            btCong.Name = "btCong";
            btCong.Size = new Size(77, 47);
            btCong.TabIndex = 8;
            btCong.Text = "+";
            btCong.UseVisualStyleBackColor = true;
            btCong.Click += btCong_Click;
            // 
            // btNhan
            // 
            btNhan.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNhan.Location = new Point(274, 375);
            btNhan.Name = "btNhan";
            btNhan.Size = new Size(77, 47);
            btNhan.TabIndex = 9;
            btNhan.Text = "*";
            btNhan.UseVisualStyleBackColor = true;
            btNhan.Click += btNhan_Click;
            // 
            // btChia
            // 
            btChia.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btChia.Location = new Point(379, 375);
            btChia.Name = "btChia";
            btChia.Size = new Size(77, 47);
            btChia.TabIndex = 10;
            btChia.Text = "/";
            btChia.UseVisualStyleBackColor = true;
            btChia.Click += btChia_Click;
            // 
            // btXoa
            // 
            btXoa.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btXoa.Location = new Point(498, 375);
            btXoa.Name = "btXoa";
            btXoa.Size = new Size(106, 47);
            btXoa.TabIndex = 11;
            btXoa.Text = "Xóa";
            btXoa.UseVisualStyleBackColor = true;
            btXoa.Click += btXoa_Click;
            // 
            // btThoat
            // 
            btThoat.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btThoat.Location = new Point(644, 375);
            btThoat.Name = "btThoat";
            btThoat.Size = new Size(120, 47);
            btThoat.TabIndex = 12;
            btThoat.Text = "Thoát";
            btThoat.UseVisualStyleBackColor = true;
            btThoat.Click += btThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btThoat);
            Controls.Add(btXoa);
            Controls.Add(btChia);
            Controls.Add(btNhan);
            Controls.Add(btCong);
            Controls.Add(btTru);
            Controls.Add(txtKetqua);
            Controls.Add(txtSom);
            Controls.Add(txtSon);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtSon;
        private TextBox txtSom;
        private TextBox txtKetqua;
        private Button btTru;
        private Button btCong;
        private Button btNhan;
        private Button btChia;
        private Button btXoa;
        private Button btThoat;
    }
}
