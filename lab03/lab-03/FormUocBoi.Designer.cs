namespace lab_03
{
    partial class FormUocBoi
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
            groupBox1 = new GroupBox();
            txtb = new TextBox();
            txta = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtKetqua = new TextBox();
            groupBox2 = new GroupBox();
            radBSCNN = new RadioButton();
            radUSCLN = new RadioButton();
            groupBox3 = new GroupBox();
            bttThoat = new Button();
            bttBoqua = new Button();
            bttTim = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtb);
            groupBox1.Controls.Add(txta);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(543, 227);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập";
            // 
            // txtb
            // 
            txtb.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtb.Location = new Point(65, 113);
            txtb.Name = "txtb";
            txtb.Size = new Size(400, 57);
            txtb.TabIndex = 3;
            // 
            // txta
            // 
            txta.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txta.Location = new Point(66, 38);
            txta.Name = "txta";
            txta.Size = new Size(400, 57);
            txta.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 130);
            label2.Name = "label2";
            label2.Size = new Size(33, 32);
            label2.TabIndex = 1;
            label2.Text = "B:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 55);
            label1.Name = "label1";
            label1.Size = new Size(34, 32);
            label1.TabIndex = 0;
            label1.Text = "A:";
            // 
            // txtKetqua
            // 
            txtKetqua.BackColor = SystemColors.InactiveCaption;
            txtKetqua.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKetqua.Location = new Point(142, 26);
            txtKetqua.Name = "txtKetqua";
            txtKetqua.Size = new Size(651, 57);
            txtKetqua.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radBSCNN);
            groupBox2.Controls.Add(radUSCLN);
            groupBox2.Location = new Point(561, 33);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(305, 206);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chọn tìm";
            // 
            // radBSCNN
            // 
            radBSCNN.AutoSize = true;
            radBSCNN.Location = new Point(17, 136);
            radBSCNN.Name = "radBSCNN";
            radBSCNN.Size = new Size(280, 36);
            radBSCNN.TabIndex = 1;
            radBSCNN.TabStop = true;
            radBSCNN.Text = "Bội số chung lớn nhất";
            radBSCNN.UseVisualStyleBackColor = true;
            // 
            // radUSCLN
            // 
            radUSCLN.AutoSize = true;
            radUSCLN.Location = new Point(17, 55);
            radUSCLN.Name = "radUSCLN";
            radUSCLN.Size = new Size(288, 36);
            radUSCLN.TabIndex = 0;
            radUSCLN.TabStop = true;
            radUSCLN.Text = "Ước số chung lớn nhất";
            radUSCLN.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(bttThoat);
            groupBox3.Controls.Add(bttBoqua);
            groupBox3.Controls.Add(txtKetqua);
            groupBox3.Controls.Add(bttTim);
            groupBox3.Location = new Point(12, 262);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(854, 176);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Kết quả";
            // 
            // bttThoat
            // 
            bttThoat.Location = new Point(614, 110);
            bttThoat.Name = "bttThoat";
            bttThoat.Size = new Size(150, 46);
            bttThoat.TabIndex = 5;
            bttThoat.Text = "Thoát";
            bttThoat.UseVisualStyleBackColor = true;
            bttThoat.Click += bttThoat_Click;
            // 
            // bttBoqua
            // 
            bttBoqua.Location = new Point(421, 110);
            bttBoqua.Name = "bttBoqua";
            bttBoqua.Size = new Size(150, 46);
            bttBoqua.TabIndex = 4;
            bttBoqua.Text = "Bỏ qua";
            bttBoqua.UseVisualStyleBackColor = true;
            bttBoqua.Click += bttBoqua_Click;
            // 
            // bttTim
            // 
            bttTim.Location = new Point(214, 110);
            bttTim.Name = "bttTim";
            bttTim.Size = new Size(150, 46);
            bttTim.TabIndex = 0;
            bttTim.Text = "Tìm";
            bttTim.UseVisualStyleBackColor = true;
            bttTim.Click += bttTim_Click;
            // 
            // FormUocBoi
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 450);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormUocBoi";
            Text = "FormUocBoi";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtKetqua;
        private TextBox txta;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private TextBox txtb;
        private RadioButton radBSCNN;
        private RadioButton radUSCLN;
        private GroupBox groupBox3;
        private Button bttThoat;
        private Button bttBoqua;
        private Button bttTim;
    }
}