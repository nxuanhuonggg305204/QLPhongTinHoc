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
using System.Diagnostics;
using QuanLySinhVien_PTTKHDT.BLL;

namespace QuanLySinhVien_PTTKHDT.GUI
{
    public partial class fGiangVien_Main : Form
    {
        
        
        public fGiangVien_Main(string maGV)
        {
            InitializeComponent();
            LoadLichDay(maGV);
        }
        public void LoadLichDay(string maGV)
        {
            BLL_GiangVien bllGV = new BLL_GiangVien();
            dataGridView_Lec.DataSource = bllGV.LoadLichDayBLL(maGV);
        }
        private void fGiangVien_Main_Load(object sender, EventArgs e)
        {
            

        }
       
        private void thôngTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fThongTInCaNhan f = new fThongTInCaNhan();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void đăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất ?", "Đăng Xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                fDangNhap f = new fDangNhap();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            
            
        }

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fSinhVien f = new fSinhVien();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void điểmDanhSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fDiemDanh f = new fDiemDanh();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void kiểmTraĐiềuKiệnDựThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fKiemTraDKDuThi f = new fKiemTraDKDuThi();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        

        private void dataGridView_Lec_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex == this.dataGridView_Lec.NewRowIndex)
            {
                return;
            }

            if (e.ColumnIndex == this.dataGridView_Lec.Columns["stt"].Index)
            {
                //e.Value = e.RowIndex;
            }
        }
    }
}
