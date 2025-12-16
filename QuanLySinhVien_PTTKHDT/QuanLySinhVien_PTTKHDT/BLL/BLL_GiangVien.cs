using QuanLySinhVien_PTTKHDT.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_PTTKHDT.BLL
{
    public class BLL_GiangVien
    {
        private static BLL_GiangVien instance;

        public static BLL_GiangVien Instance
        {
            get { if (instance == null) instance = new BLL_GiangVien(); return instance; }
            private set => instance = value;
        }
        public DataTable LoadLichDayBLL(string maGV)
        {
            DAL_GiangVien dalGV = new DAL_GiangVien();
            DataTable dt = new DataTable();
            dt = dalGV.LoadLichDayDAL(maGV);
            return dt;
        }
        public BLL_GiangVien() { }

        public DataTable DanhSach()
        {
            return BLL_GiangVien.Instance.DanhSach();
        }
    }
}
