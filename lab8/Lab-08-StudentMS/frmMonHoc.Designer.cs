namespace Lab_08_StudentMS
{
    partial class frmMonHoc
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
            bttXoa = new Button();
            bttLuu = new Button();
            bttThem = new Button();
            txtMaMH = new TextBox();
            label2 = new Label();
            label1 = new Label();
            dgvMonHoc = new DataGridView();
            txtSoTiet = new TextBox();
            label3 = new Label();
            txtTenMH = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvMonHoc).BeginInit();
            SuspendLayout();
            // 
            // bttXoa
            // 
            bttXoa.BackColor = Color.IndianRed;
            bttXoa.Cursor = Cursors.Hand;
            bttXoa.FlatAppearance.BorderSize = 0;
            bttXoa.FlatAppearance.MouseOverBackColor = Color.Firebrick;
            bttXoa.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttXoa.Location = new Point(629, 180);
            bttXoa.Name = "bttXoa";
            bttXoa.Size = new Size(123, 65);
            bttXoa.TabIndex = 28;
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
            bttLuu.Location = new Point(629, 92);
            bttLuu.Name = "bttLuu";
            bttLuu.Size = new Size(123, 65);
            bttLuu.TabIndex = 27;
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
            bttThem.Location = new Point(629, 12);
            bttThem.Name = "bttThem";
            bttThem.Size = new Size(123, 65);
            bttThem.TabIndex = 26;
            bttThem.Text = "Thêm";
            bttThem.UseVisualStyleBackColor = false;
            bttThem.Click += bttThem_Click;
            // 
            // txtMaMH
            // 
            txtMaMH.Location = new Point(185, 23);
            txtMaMH.Name = "txtMaMH";
            txtMaMH.Size = new Size(372, 39);
            txtMaMH.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 92);
            label2.Name = "label2";
            label2.Size = new Size(98, 32);
            label2.TabIndex = 23;
            label2.Text = "Tên MH";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 26);
            label1.Name = "label1";
            label1.Size = new Size(94, 32);
            label1.TabIndex = 22;
            label1.Text = "Mã MH";
            // 
            // dgvMonHoc
            // 
            dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMonHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonHoc.Location = new Point(28, 269);
            dgvMonHoc.Name = "dgvMonHoc";
            dgvMonHoc.RowHeadersWidth = 82;
            dgvMonHoc.Size = new Size(724, 426);
            dgvMonHoc.TabIndex = 21;
            // 
            // txtSoTiet
            // 
            txtSoTiet.Location = new Point(185, 159);
            txtSoTiet.Name = "txtSoTiet";
            txtSoTiet.Size = new Size(372, 39);
            txtSoTiet.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 166);
            label3.Name = "label3";
            label3.Size = new Size(83, 32);
            label3.TabIndex = 29;
            label3.Text = "Số tiết";
            // 
            // txtTenMH
            // 
            txtTenMH.Location = new Point(185, 92);
            txtTenMH.Name = "txtTenMH";
            txtTenMH.Size = new Size(372, 39);
            txtTenMH.TabIndex = 31;
            // 
            // frmMonHoc
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(787, 707);
            Controls.Add(txtTenMH);
            Controls.Add(txtSoTiet);
            Controls.Add(label3);
            Controls.Add(bttXoa);
            Controls.Add(bttLuu);
            Controls.Add(bttThem);
            Controls.Add(txtMaMH);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvMonHoc);
            Name = "frmMonHoc";
            Text = "frmMonHoc";
            Load += frmMonHoc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMonHoc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bttXoa;
        private Button bttLuu;
        private Button bttThem;
        private TextBox txtTenKhoa;
        private TextBox txtMaMH;
        private Label label2;
        private Label label1;
        private DataGridView dgvMonHoc;
        private TextBox txtSoTiet;
        private Label label3;
        private TextBox txtTenMH;
    }
}