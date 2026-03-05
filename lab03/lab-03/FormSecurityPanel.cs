using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic.Logging;


namespace lab_03
{
    public partial class FormSecurityPanel : Form
    {
        public FormSecurityPanel()
        {
            InitializeComponent();
            this.KeyPreview = true;

        }


        private void bttC_Click(object sender, EventArgs e)
        {
            txtShow.Clear();
        }

        private void bttNumberClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtShow.Text += btn.Text;
        }

        private void bttThang_Click(object sender, EventArgs e)
        {
            string code = txtShow.Text;
            string time = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
            string result;

            switch (code)
            {
                case "1645":
                case "1689":
                    result = "Anh Tuan";
                    break;

                case "8345":
                    result = "Ngoc Hai";
                    break;

                case "9998":
                case "1006":
                case "1008":
                    result = "Van Nam";
                    break;

                default:
                    result = "Restricted Access!";
                    break;
            }

            string log = time + "    " + result;

            lbxAccessLog.Items.Add(log);
            WriteLogToFile(log);   // ✅ GHI FILE

            txtShow.Clear();

        }
        private void WriteLogToFile(string log)
        {
            string path = @"D:\PhamAnhTuan\Ky8\CongNghe.Net\lab03\access_log.txt";
            File.AppendAllText(path, log + Environment.NewLine);

        }

        private void FormSecurityPanel_KeyDown(object sender, KeyEventArgs e)
        {
            // Phím số 0–9
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                txtShow.Text += (e.KeyCode - Keys.D0).ToString();
            }
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            {
                txtShow.Text += (e.KeyCode - Keys.NumPad0).ToString();
            }
            // Enter = nút #
            else if (e.KeyCode == Keys.Enter)
            {
                bttThang_Click(null, null);
            }
            // Backspace
            else if (e.KeyCode == Keys.Back)
            {
                if (txtShow.Text.Length > 0)
                    txtShow.Text = txtShow.Text.Substring(0, txtShow.Text.Length - 1);
            }
            // ESC = Clear
            else if (e.KeyCode == Keys.Escape)
            {
                txtShow.Clear();
            }
        }
    }
}
