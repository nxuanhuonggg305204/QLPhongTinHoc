using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLySinhVien_PTTKHDT.BLL;

namespace QuanLySinhVien_PTTKHDT.GUI
{
    public partial class fSinhVien_Main : Form
    {
        
        public fSinhVien_Main(string maSV)
        {
            InitializeComponent();
            LoadLichHoc(maSV);
        }   

        public void LoadLichHoc(string maSV)
        {
            BLL_SinhVien bllSV = new BLL_SinhVien();
            dataGridView_S.DataSource = bllSV.LoadLichHocBLL(maSV);
        }



        private void fLichHocSinhVien_Load(object sender, EventArgs e)
        {
            
        }

        private void thôngTinCáNhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fThongTInCaNhan f = new fThongTInCaNhan();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất ?", "Đăng Xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                fDangNhap f = new fDangNhap();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }

        }

        private void fSinhVien_Main_Load(object sender, EventArgs e)
        {

        }

        
        private void dataGridView_S_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex == this.dataGridView_S.NewRowIndex)
            {
                return;
            }

            if (e.ColumnIndex == this.dataGridView_S.Columns["stt"].Index)
            {
                //e.Value = e.RowIndex;
            }

        }
    }
}
