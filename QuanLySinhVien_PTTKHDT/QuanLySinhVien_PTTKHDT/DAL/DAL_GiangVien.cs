using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien_PTTKHDT.DAL
{
    public class DAL_GiangVien : KetNoiCSDL
    {
        //Ket noi CSDL

        private static DAL_GiangVien instance;

        public static DAL_GiangVien Instance
        {
            get { if (instance == null) instance = new DAL_GiangVien(); return instance; }
            private set => instance = value;
        }

        public DataTable LoadLichDayDAL(string maGV)
        {
            DataTable dt = new DataTable();
            dt = LoadLichDayDTO(maGV);
            return dt;
        }
        public DAL_GiangVien() { }

    }
}
