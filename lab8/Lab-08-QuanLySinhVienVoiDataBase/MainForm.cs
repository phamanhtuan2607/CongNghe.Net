using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab_08_QuanLySinhVienVoiDataBase
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void tsbShowSinhVien_Click(object sender, EventArgs e)
        {
            SinhVien f = new SinhVien();
            f.MdiParent = this;
            f.Show();
        }
    }
}
