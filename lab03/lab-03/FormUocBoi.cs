using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lab_03
{
    public partial class FormUocBoi : Form
    {
        public FormUocBoi()
        {
            InitializeComponent();
        }

        private int timUSCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (a != b)
            {
                if (a > b)
                    a -= b;
                else
                    b -= a;
            }
            return a;
        }

        private int timBSCNN(int a, int b)
        {
            return (a * b) / timUSCLN(a, b);
        }

        private void bttThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void bttTim_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txta.Text);
            int b = int.Parse(txtb.Text);
            if (radUSCLN.Checked)
            {
                txtKetqua.Text = timUSCLN(a, b).ToString();
            }
            else if (radBSCNN.Checked)
            {
                txtKetqua.Text = timBSCNN(a, b).ToString();
            }
        }

        private void bttBoqua_Click(object sender, EventArgs e)
        {
            txta.Clear();
            txtb.Clear();
            txtKetqua.Clear();
            txta.Focus();
        }
    }

}
