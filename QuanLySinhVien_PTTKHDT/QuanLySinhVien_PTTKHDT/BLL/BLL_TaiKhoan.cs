using QuanLySinhVien_PTTKHDT.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace QuanLySinhVien_PTTKHDT.BLL
{
    public class BLL_TaiKhoan
    {
        private static BLL_TaiKhoan instance;

        public static BLL_TaiKhoan Instance
        {
            get { if (instance == null) instance = new BLL_TaiKhoan(); return instance; }
            private set => instance = value;
        }

        private BLL_TaiKhoan() { }

        public DataTable DanhSach()
        {
            return DAL_TaiKhoan.Instance.DanhSach();
        }

        public bool Them(string maTK, string matkhau, string maQuyen)
        {
            matkhau = HeTHong.Hash(matkhau);
            return DAL_TaiKhoan.Instance.Them(maTK, matkhau, maQuyen);

        }

    }
}
