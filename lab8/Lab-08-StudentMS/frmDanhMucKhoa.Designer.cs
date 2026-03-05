namespace Lab_08_StudentMS
{
    partial class frmDanhMucKhoa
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
            dgvKhoa = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            txtMaKhoa = new TextBox();
            txtTenKhoa = new TextBox();
            bttXoa = new Button();
            bttLuu = new Button();
            bttThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            SuspendLayout();
            // 
            // dgvKhoa
            // 
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Location = new Point(26, 250);
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.RowHeadersWidth = 82;
            dgvKhoa.Size = new Size(521, 283);
            dgvKhoa.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 34);
            label1.Name = "label1";
            label1.Size = new Size(107, 32);
            label1.TabIndex = 2;
            label1.Text = "Mã khoa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 100);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 3;
            label2.Text = "Tên khoa";
            // 
            // txtMaKhoa
            // 
            txtMaKhoa.Location = new Point(175, 31);
            txtMaKhoa.Name = "txtMaKhoa";
            txtMaKhoa.Size = new Size(372, 39);
            txtMaKhoa.TabIndex = 4;
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(175, 93);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(372, 39);
            txtTenKhoa.TabIndex = 5;
            // 
            // bttXoa
            // 
            bttXoa.Location = new Point(424, 165);
            bttXoa.Name = "bttXoa";
            bttXoa.Size = new Size(123, 67);
            bttXoa.TabIndex = 20;
            bttXoa.Text = "Xóa";
            bttXoa.UseVisualStyleBackColor = true;
            bttXoa.Click += bttXoa_Click;
            // 
            // bttLuu
            // 
            bttLuu.Location = new Point(223, 165);
            bttLuu.Name = "bttLuu";
            bttLuu.Size = new Size(123, 67);
            bttLuu.TabIndex = 19;
            bttLuu.Text = "Lưu";
            bttLuu.UseVisualStyleBackColor = true;
            bttLuu.Click += bttLuu_Click;
            // 
            // bttThem
            // 
            bttThem.Location = new Point(27, 165);
            bttThem.Name = "bttThem";
            bttThem.Size = new Size(123, 67);
            bttThem.TabIndex = 18;
            bttThem.Text = "Thêm";
            bttThem.UseVisualStyleBackColor = true;
            bttThem.Click += bttThem_Click;
            // 
            // frmDanhMucKhoa
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 545);
            Controls.Add(bttXoa);
            Controls.Add(bttLuu);
            Controls.Add(bttThem);
            Controls.Add(txtTenKhoa);
            Controls.Add(txtMaKhoa);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvKhoa);
            Name = "frmDanhMucKhoa";
            Text = "frmDanhMucKhoa";
            Load += frmDanhMucKhoa_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvKhoa;
        private Label label1;
        private Label label2;
        private TextBox txtMaKhoa;
        private TextBox txtTenKhoa;
        private Button bttXoa;
        private Button bttLuu;
        private Button bttThem;
    }
}