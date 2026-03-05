namespace Lab_08_StudentMS
{
    partial class frmKetQua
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
            txtDiem = new TextBox();
            label3 = new Label();
            txtMaSV = new TextBox();
            label2 = new Label();
            label1 = new Label();
            dgvKetQua = new DataGridView();
            cbbMaMH = new ComboBox();
            bttXoa = new Button();
            bttLuu = new Button();
            bttThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(183, 183);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(372, 39);
            txtDiem.TabIndex = 37;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 190);
            label3.Name = "label3";
            label3.Size = new Size(102, 32);
            label3.TabIndex = 36;
            label3.Text = "Điểm số";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(183, 47);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(372, 39);
            txtMaSV.TabIndex = 35;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 116);
            label2.Name = "label2";
            label2.Size = new Size(94, 32);
            label2.TabIndex = 34;
            label2.Text = "Mã MH";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 50);
            label1.Name = "label1";
            label1.Size = new Size(83, 32);
            label1.TabIndex = 33;
            label1.Text = "Mã SV";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Location = new Point(29, 285);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.RowHeadersWidth = 82;
            dgvKetQua.Size = new Size(728, 339);
            dgvKetQua.TabIndex = 32;
            // 
            // cbbMaMH
            // 
            cbbMaMH.FormattingEnabled = true;
            cbbMaMH.Location = new Point(183, 116);
            cbbMaMH.Name = "cbbMaMH";
            cbbMaMH.Size = new Size(372, 40);
            cbbMaMH.TabIndex = 39;
            // 
            // bttXoa
            // 
            bttXoa.BackColor = Color.IndianRed;
            bttXoa.Cursor = Cursors.Hand;
            bttXoa.FlatAppearance.BorderSize = 0;
            bttXoa.FlatAppearance.MouseOverBackColor = Color.Firebrick;
            bttXoa.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttXoa.Location = new Point(634, 186);
            bttXoa.Name = "bttXoa";
            bttXoa.Size = new Size(123, 65);
            bttXoa.TabIndex = 42;
            bttXoa.Text = "Xóa";
            bttXoa.UseVisualStyleBackColor = false;
            bttXoa.Click += bttXoa_Click;
            // 
            // bttLuu
            // 
            bttLuu.BackColor = Color.SeaGreen;
            bttLuu.Cursor = Cursors.Hand;
            bttLuu.FlatAppearance.BorderSize = 0;
            bttLuu.FlatAppearance.MouseOverBackColor = Color.ForestGreen;
            bttLuu.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttLuu.Location = new Point(634, 98);
            bttLuu.Name = "bttLuu";
            bttLuu.Size = new Size(123, 65);
            bttLuu.TabIndex = 41;
            bttLuu.Text = "Lưu";
            bttLuu.UseVisualStyleBackColor = false;
            bttLuu.Click += bttLuu_Click;
            // 
            // bttThem
            // 
            bttThem.BackColor = Color.DodgerBlue;
            bttThem.Cursor = Cursors.Hand;
            bttThem.FlatAppearance.BorderSize = 0;
            bttThem.FlatAppearance.MouseOverBackColor = Color.RoyalBlue;
            bttThem.FlatStyle = FlatStyle.Flat;
            bttThem.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttThem.Location = new Point(634, 18);
            bttThem.Name = "bttThem";
            bttThem.Size = new Size(123, 65);
            bttThem.TabIndex = 40;
            bttThem.Text = "Thêm";
            bttThem.UseVisualStyleBackColor = false;
            bttThem.Click += bttThem_Click;
            // 
            // frmKetQua
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 636);
            Controls.Add(bttXoa);
            Controls.Add(bttLuu);
            Controls.Add(bttThem);
            Controls.Add(cbbMaMH);
            Controls.Add(txtDiem);
            Controls.Add(label3);
            Controls.Add(txtMaSV);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvKetQua);
            Name = "frmKetQua";
            Text = "frmKetQua";
            Load += frmKetQua_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtDiem;
        private Label label3;
        private TextBox txtMaSV;
        private Label label2;
        private Label label1;
        private DataGridView dgvKetQua;
        private ComboBox cbbMaMH;
        private Button bttXoa;
        private Button bttLuu;
        private Button bttThem;
    }
}