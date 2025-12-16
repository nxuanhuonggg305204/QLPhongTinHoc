using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_PTTKHDT.DAL
{
    public class DAL_TaiKhoan
    {
        //Ket noi CSDL

        private static DAL_TaiKhoan instance;

        public static DAL_TaiKhoan Instance
        {
            get { if (instance == null) instance = new DAL_TaiKhoan(); return instance; }
            private set => instance = value;
        }

        private DAL_TaiKhoan() { }

        public bool Them(string maTK, string matkhau, string maQuyen)
        {
            string sql = "Insert into TaiKhoan(maTK, matKhau, maQuyen) values(@maTK, @matKhau, @maQuyen)";
            return KetNoiCSDL.Instance.ExcuteNonQuery(sql, new object[] { maTK, matkhau, maQuyen });
        }

        public bool Sua(string maTK, string matkhau, string maQuyen)
        {
            string sql = "Update TaiKhoan set maTK = @maTK, matKhau = @matKhau, maQuyen = @maQuyen where maTK = @maTK)";
            return KetNoiCSDL.Instance.ExcuteNonQuery(sql, new object[] { maTK, matkhau, maQuyen });
        }

        public bool Xoa(string maTK)
        {
            string sql = "delete from TaiKhoan where maTK = @maTK, maQuyen = @maQuyen where maTK = @maTK)";
            return KetNoiCSDL.Instance.ExcuteNonQuery(sql, new object[] { maTK });
        }

        public DataTable DanhSach()
        {
            return KetNoiCSDL.Instance.ExcuteQuery("select * from TaiKhoan");
        }
    }
}
