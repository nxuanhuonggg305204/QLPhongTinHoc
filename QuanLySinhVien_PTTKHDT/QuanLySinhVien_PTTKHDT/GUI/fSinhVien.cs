using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLySinhVien_PTTKHDT.GUI
{
    public partial class fSinhVien : Form
    {
        SqlConnection connection;
        string str = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QuanLyThucHanh;Integrated Security=True;Encrypt=False";

        public fSinhVien()
        {
            InitializeComponent();
        }

        private void fSinhVien_Main_Load(object sender, EventArgs e)
        {
            try
            {
                // Kết nối đến cơ sở dữ liệu
                connection = new SqlConnection(str);
                connection.Open();

                // Truy vấn dữ liệu từ bảng SinhVien
                string query = "SELECT maSV, tenSV, phai, ngaySinh, diaChi FROM SinhVien";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.CommandType = CommandType.Text;

                // Đổ dữ liệu vào DataTable và gán vào DataGridView
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dataGridView_taiKhoan.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void dataGridView_SV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_taiKhoan.Rows[e.RowIndex];
                MessageBox.Show($"Bạn đã chọn sinh viên: {row.Cells["tenSV"].Value} - Mã SV: {row.Cells["maSV"].Value}");
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
