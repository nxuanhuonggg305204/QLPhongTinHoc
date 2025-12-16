using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien_PTTKHDT.GUI
{
    public partial class fAdmin_Main : Form
    {
        public fAdmin_Main()
        {
            InitializeComponent();
        }

        private void tạoGiảngViênMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýGiảngViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fGiangVien f = new fGiangVien();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void TaikhoanToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fSinhVien f = new fSinhVien();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}
