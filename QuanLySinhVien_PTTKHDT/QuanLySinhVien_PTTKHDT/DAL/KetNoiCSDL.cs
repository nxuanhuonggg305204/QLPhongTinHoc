using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien_PTTKHDT.DAL
{
    public class KetNoiCSDL
    {
        // Chuoi ket noi CSDL
        protected string connectionString = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QuanLyPTH;Integrated Security=True;Encrypt=False";
        protected static KetNoiCSDL instance;

        public static KetNoiCSDL Instance
        {
            get { if (instance == null) instance = new KetNoiCSDL(); return instance; }
            private set => instance = value;
        }

        public class SqlConnectionData
        {
            public static SqlConnection Connect()
            {
                string strcon = @"Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=QuanLyPTH;Integrated Security=True;Encrypt=False";
                SqlConnection con = new SqlConnection(strcon);
                return con;
            }
        }

        protected KetNoiCSDL() { }

        public static DataTable LoadLichHocDTO(string maSV)
        {
            SqlCommand cmd;
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            SqlConnection conn = SqlConnectionData.Connect();
            conn.Open();
            string query = @"SELECT
                                LH.maLop,
                                M.tenMon,
                                LH.tietHoc,
                                GV.tenGV,
                                PTH.maPhong,
                                M.ngayBatDau,
                                M.ngayKetThuc
                            FROM
                                SinhVien SV
                            JOIN
                                DangKy DK ON SV.maSV = DK.maSV
                            JOIN
                                LopThucHanh LH ON DK.maLop = LH.maLop
                            JOIN
                                MonThucHanh M ON LH.maMon = M.maMon
                            JOIN
                                GiangVien GV ON LH.maGV = GV.maGV
                            JOIN
                                PhongThucHanh PTH ON LH.maPhong = PTH.maPhong
                            WHERE
                                SV.maSV = @maSV
                            ORDER BY
                                M.ngayBatDau;
                        ";
            cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maSV", maSV);
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            da.SelectCommand = cmd;
            da.Fill(dt);
            conn.Close();
            return dt;
        }


        public static DataTable LoadLichDayDTO(string maGV)
        {
            SqlCommand cmd;
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            SqlConnection conn = SqlConnectionData.Connect();
            conn.Open();
            string query = @"SELECT
                                LH.maLop ,
                                MTH.tenMon,
                                LH.tietHoc ,
                                PTH.maPhong ,
                                PTH.trangThai ,
                                MTH.ngayBatDau ,
                                MTH.ngayKetThuc 
                            FROM 
                                GiangVien GV
                            JOIN 
                                LopThucHanh LH ON GV.maGV = LH.maGV
                            JOIN 
                                MonThucHanh MTH ON LH.maMon = MTH.maMon
                            JOIN 
                                PhongThucHanh PTH ON LH.maPhong = PTH.maPhong
                            WHERE 
                                GV.maGV = @maGV;
            
                                    ";
            cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maGV", maGV);
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            da.SelectCommand = cmd;
            da.Fill(dt);
            conn.Close();
            return dt;
        }

        //Lay danh sach
        public DataTable ExcuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString)) 
            { 
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                if(parameter != null)
                {
                    string[] listParams = query.Split(' ');

                    int i = 0;
                    foreach (string item in listParams)
                    {
                        if(item.Contains('@')) 
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.Fill(data);
                connection.Close();

            }
            return data;
        }

        //Them, sua, xoa
        public bool ExcuteNonQuery(string query, object[] parameter = null)  
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString)) 
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                if(parameter != null)
                {
                    string[] listParams = query.Split(' ');
                    int i = 0;
                    foreach (string item in listParams)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter); i++;
                        }
                    }
                }

                data = command.ExecuteNonQuery();
                connection.Close();
            }
            return data > 0;
        }
    }
}
