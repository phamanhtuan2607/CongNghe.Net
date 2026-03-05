using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace Lab_08_QuanLySinhVienVoiDataBase
{
    public partial class SinhVien : Form
    {
        string connectionString =
        "Server=AnhTuan\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public SinhVien()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            string sql = "SELECT * FROM SinhVien";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvSinhVien.DataSource = dt;
        }

     

        private void dgvSinhVien_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
    

