using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using QuanLySinhVien_PTTKHDT.GUI;

namespace QuanLySinhVien_PTTKHDT
{
    public partial class fDangNhap : Form
    {
        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QuanLyPTH;Integrated Security=True;Encrypt=False";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        public fDangNhap()
        {
            InitializeComponent();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void fDangNhap_Load(object sender, EventArgs e)
        {
            
        }
        public string taikhoan = "";
        public string loaiTK = "";
        //public string password = "password";
        /*
        private void btn_login_Click(object sender, EventArgs e)
        {
            
            fGiangVien_Main f = new fGiangVien_Main();
            this.Hide();
            f.ShowDialog();
            this.Show();
            

            fGiangVien_Main fGV = new fGiangVien_Main();
            this.Hide();
            fGV.ShowDialog();
            this.Show();


            if (string.IsNullOrEmpty(tb_loginName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản !");
                tb_loginName.Select();
                return;
            }
            if (string.IsNullOrEmpty(tb_password.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu !");
                tb_password.Select();
                return;
            }
            if (string.IsNullOrEmpty(cbb_accountType.Text))
            {
                MessageBox.Show("Vui lòng chọn loại tài khoản !");
                cbb_accountType.Select();
                return;
            }

        }
        */
        private void cbb_accountType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(tb_loginName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!");
                tb_loginName.Select();
                return;
            }
            if (string.IsNullOrEmpty(tb_password.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                tb_password.Select();
                return;
            }

            try
            {
                using (connection = new SqlConnection(str))
                {
                    connection.Open();

                    // Query kiểm tra 
                    string query = @"
            SELECT SV.maSV AS Username, Q.tenQuyen
            FROM TaiKhoan TK
            JOIN Quyen Q ON TK.maQuyen = Q.maQuyen
            JOIN SinhVien SV ON SV.maTK = TK.maTK
            WHERE SV.maSV = @username AND TK.matKhau = @password

            UNION ALL

            SELECT GV.maGV AS Username, Q.tenQuyen
            FROM TaiKhoan TK
            JOIN Quyen Q ON TK.maQuyen = Q.maQuyen
            JOIN GiangVien GV ON GV.maTK = TK.maTK
            WHERE GV.maGV = @username AND TK.matKhau = @password

            UNION ALL

            SELECT PGV.maPhong AS Username, Q.tenQuyen
            FROM TaiKhoan TK
            JOIN Quyen Q ON TK.maQuyen = Q.maQuyen
            JOIN PhongGiaoVu PGV ON PGV.maTK = TK.maTK
            WHERE PGV.maPhong = @username AND TK.matKhau = @password";

                    command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@username", tb_loginName.Text);
                    command.Parameters.AddWithValue("@password", tb_password.Text);

                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string username = reader["Username"].ToString();
                        string loaiQuyen = reader["tenQuyen"].ToString();

                        MessageBox.Show("Đăng nhập thành công với quyền: " + loaiQuyen);

                        // Xử lý phân quyền
                        if (loaiQuyen == "Admin")
                        {
                            fAdmin_Main adminForm = new fAdmin_Main();
                            this.Hide();
                            adminForm.ShowDialog();
                        }
                        else if (loaiQuyen == "Giang Vien")
                        {
                            fGiangVien_Main gvForm = new fGiangVien_Main(username);
                            this.Hide();
                            gvForm.ShowDialog();
                        }
                        else if (loaiQuyen == "Sinh Vien")
                        {
                            fSinhVien_Main svForm = new fSinhVien_Main(username);
                            this.Hide();
                            svForm.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Quyền không xác định!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!");
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }

            
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {

        }
    }
}
