using QuanLySinhVien_PTTKHDT.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_PTTKHDT.BLL
{
    public class BLL_SinhVien
    {
        private static BLL_SinhVien instance;

        public static BLL_SinhVien Instance
        {
            get { if (instance == null) instance = new BLL_SinhVien(); return instance; }
            private set => instance = value;
        }
        public DataTable LoadLichHocBLL(string maSV)
        {
            DAL_SinhVien dalSV = new DAL_SinhVien();
            DataTable dt = new DataTable();
            dt = dalSV.LoadLichHocDAL(maSV);
            return dt;
        }
        public BLL_SinhVien() { }

        public DataTable DanhSach()
        {
            return DAL_SinhVien.Instance.DanhSach();
        }
        /*
        public bool Them(string tenTK, string matkhau, string maQuyen)
        {
            matkhau = HeTHong.Hash(matkhau);
            return DAL_SinhVien.Instance.Them(tenTK, matkhau, maQuyen);

        }
        */
    }
}
