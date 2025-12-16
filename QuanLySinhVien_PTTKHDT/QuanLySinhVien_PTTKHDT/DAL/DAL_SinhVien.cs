using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_PTTKHDT.DAL
{
    public class DAL_SinhVien : KetNoiCSDL
    {
        //Ket noi CSDL

        private static DAL_SinhVien instance;

        public static DAL_SinhVien Instance
        {
            get { if (instance == null) instance = new DAL_SinhVien(); return instance; }
            private set => instance = value;
        }


        public DataTable LoadLichHocDAL(string maSV)
        {
            DataTable dt = new DataTable();
            dt = LoadLichHocDTO(maSV);
            return dt;
        }
        
        public bool Them(string tenTaiKhoan, string matkhau, string loaiTaiKhoan)
        {
            string sql = "Insert into TaiKhoan(tenTK, matKhau, maQuyen) values(@tenTK, @matKhau, @loaiTK)";
            return KetNoiCSDL.Instance.ExcuteNonQuery(sql, new object[] { tenTaiKhoan, matkhau, loaiTaiKhoan });
        }

        public bool Sua(string tenTaiKhoan, string matkhau, string loaiTaiKhoan, int maTaiKhoan)
        {
            string sql = "Update TaiKhoan set tenTK = @tenTK, matKhau = @matKhau, loaiTK = @loaiTK where maTK = @maTK)";
            return KetNoiCSDL.Instance.ExcuteNonQuery(sql, new object[] { tenTaiKhoan, matkhau, loaiTaiKhoan, maTaiKhoan });
        }

        public bool Xoa(int maTaiKhoan)
        {
            string sql = "delete from TaiKhoan where maTaiKhoan = @maTK @loaiTK where maTK = @maTK)";
            return KetNoiCSDL.Instance.ExcuteNonQuery(sql, new object[] { maTaiKhoan });
        }
        
        public DataTable DanhSach()
        {
            return KetNoiCSDL.Instance.ExcuteQuery("select * from SinhVien");
        }
    }
}
