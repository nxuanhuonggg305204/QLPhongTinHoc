using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLySinhVien_PTTKHDT.GUI
{
    public partial class fKiemTraDKDuThi : Form
    {
        public fKiemTraDKDuThi()
        {
            InitializeComponent();
        }

        private void l_manageLecture_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // Chuỗi kết nối
        private string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QuanLyPTH;Integrated Security=True;Encrypt=False";

        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Truy vấn SQL để lấy dữ liệu
                    string query = "SELECT maSV, hoTen, maLop, monHoc, ngayThi FROM DangKyDuThi";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                    // Đổ dữ liệu vào DataTable
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    // Gán dữ liệu cho DataGridView
                    dataGridView1.DataSource = table;

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT maSV, hoTen, maLop, monHoc, ngayThi FROM DangKyDuThi";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void fKiemTraDKDuThi_Load(object sender, EventArgs e)
        {
            LoadData(); // Gọi hàm LoadData khi form load
        }


        private void btn_Back_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát ?", "Đăng Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                fAdmin_Main f = new fAdmin_Main();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
        }
    }
}
