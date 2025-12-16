namespace QuanLySinhVien_PTTKHDT.GUI
{
    partial class fGiangVien_Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.tàiKhoảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýSinhViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.điểmDanhSinhViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trợGiúpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.l_manageLecture = new System.Windows.Forms.Label();
            this.l_listObject = new System.Windows.Forms.Label();
            this.quanLyThucHanhDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLyThucHanhDataSet = new QuanLySinhVien_PTTKHDT.QuanLyThucHanhDataSet();
            this.lichDayBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLyThucHanhDataSet3 = new QuanLySinhVien_PTTKHDT.QuanLyThucHanhDataSet3();
            this.l_scheduleL = new System.Windows.Forms.Label();
            this.quanLyThucHanhDataSetBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.lichHocTableAdapter = new QuanLySinhVien_PTTKHDT.QuanLyThucHanhDataSet2TableAdapters.LichHocTableAdapter();
            this.lichDayTableAdapter = new QuanLySinhVien_PTTKHDT.QuanLyThucHanhDataSet3TableAdapters.LichDayTableAdapter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView_Lec = new System.Windows.Forms.DataGridView();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lichDayBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSet3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSetBindingSource1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Lec)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1055, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tàiKhoảnToolStripMenuItem,
            this.chứcNăngToolStripMenuItem,
            this.trợGiúpToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1055, 28);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // tàiKhoảnToolStripMenuItem
            // 
            this.tàiKhoảnToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thôngTToolStripMenuItem,
            this.đăngToolStripMenuItem});
            this.tàiKhoảnToolStripMenuItem.Name = "tàiKhoảnToolStripMenuItem";
            this.tàiKhoảnToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.tàiKhoảnToolStripMenuItem.Text = "Tài khoản";
            // 
            // thôngTToolStripMenuItem
            // 
            this.thôngTToolStripMenuItem.Name = "thôngTToolStripMenuItem";
            this.thôngTToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.thôngTToolStripMenuItem.Text = "Thông tin cá nhân";
            this.thôngTToolStripMenuItem.Click += new System.EventHandler(this.thôngTToolStripMenuItem_Click);
            // 
            // đăngToolStripMenuItem
            // 
            this.đăngToolStripMenuItem.Name = "đăngToolStripMenuItem";
            this.đăngToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.đăngToolStripMenuItem.Text = "Đăng xuất";
            this.đăngToolStripMenuItem.Click += new System.EventHandler(this.đăngToolStripMenuItem_Click);
            // 
            // chứcNăngToolStripMenuItem
            // 
            this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýSinhViênToolStripMenuItem,
            this.điểmDanhSinhViênToolStripMenuItem,
            this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem});
            this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(96, 24);
            this.chứcNăngToolStripMenuItem.Text = "Chức Năng";
            // 
            // quảnLýSinhViênToolStripMenuItem
            // 
            this.quảnLýSinhViênToolStripMenuItem.Name = "quảnLýSinhViênToolStripMenuItem";
            this.quảnLýSinhViênToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.quảnLýSinhViênToolStripMenuItem.Text = "Quản lý sinh viên";
            this.quảnLýSinhViênToolStripMenuItem.Click += new System.EventHandler(this.quảnLýSinhViênToolStripMenuItem_Click);
            // 
            // điểmDanhSinhViênToolStripMenuItem
            // 
            this.điểmDanhSinhViênToolStripMenuItem.Name = "điểmDanhSinhViênToolStripMenuItem";
            this.điểmDanhSinhViênToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.điểmDanhSinhViênToolStripMenuItem.Text = "Điểm danh sinh viên";
            this.điểmDanhSinhViênToolStripMenuItem.Click += new System.EventHandler(this.điểmDanhSinhViênToolStripMenuItem_Click);
            // 
            // kiểmTraĐiềuKiệnDựThiToolStripMenuItem
            // 
            this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem.Name = "kiểmTraĐiềuKiệnDựThiToolStripMenuItem";
            this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem.Text = "Kiểm tra điều kiện dự thi";
            this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem.Click += new System.EventHandler(this.kiểmTraĐiềuKiệnDựThiToolStripMenuItem_Click);
            // 
            // trợGiúpToolStripMenuItem
            // 
            this.trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            this.trợGiúpToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // l_manageLecture
            // 
            this.l_manageLecture.AutoSize = true;
            this.l_manageLecture.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_manageLecture.Location = new System.Drawing.Point(474, 81);
            this.l_manageLecture.Name = "l_manageLecture";
            this.l_manageLecture.Size = new System.Drawing.Size(0, 26);
            this.l_manageLecture.TabIndex = 19;
            // 
            // l_listObject
            // 
            this.l_listObject.AutoSize = true;
            this.l_listObject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_listObject.Location = new System.Drawing.Point(25, 105);
            this.l_listObject.Name = "l_listObject";
            this.l_listObject.Size = new System.Drawing.Size(148, 22);
            this.l_listObject.TabIndex = 22;
            this.l_listObject.Text = "Danh Sách Môn :\r\n";
            // 
            // quanLyThucHanhDataSetBindingSource
            // 
            this.quanLyThucHanhDataSetBindingSource.DataSource = this.quanLyThucHanhDataSet;
            this.quanLyThucHanhDataSetBindingSource.Position = 0;
            // 
            // quanLyThucHanhDataSet
            // 
            this.quanLyThucHanhDataSet.DataSetName = "QuanLyThucHanhDataSet";
            this.quanLyThucHanhDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lichDayBindingSource
            // 
            this.lichDayBindingSource.DataMember = "LichDay";
            this.lichDayBindingSource.DataSource = this.quanLyThucHanhDataSet3;
            // 
            // quanLyThucHanhDataSet3
            // 
            this.quanLyThucHanhDataSet3.DataSetName = "QuanLyThucHanhDataSet3";
            this.quanLyThucHanhDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // l_scheduleL
            // 
            this.l_scheduleL.AutoSize = true;
            this.l_scheduleL.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_scheduleL.Location = new System.Drawing.Point(473, 28);
            this.l_scheduleL.Name = "l_scheduleL";
            this.l_scheduleL.Size = new System.Drawing.Size(117, 33);
            this.l_scheduleL.TabIndex = 20;
            this.l_scheduleL.Text = "Lịch Dạy";
            // 
            // quanLyThucHanhDataSetBindingSource1
            // 
            this.quanLyThucHanhDataSetBindingSource1.DataSource = this.quanLyThucHanhDataSet;
            this.quanLyThucHanhDataSetBindingSource1.Position = 0;
            // 
            // lichHocTableAdapter
            // 
            this.lichHocTableAdapter.ClearBeforeFill = true;
            // 
            // lichDayTableAdapter
            // 
            this.lichDayTableAdapter.ClearBeforeFill = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView_Lec);
            this.panel1.Location = new System.Drawing.Point(29, 146);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1003, 415);
            this.panel1.TabIndex = 23;
            // 
            // dataGridView_Lec
            // 
            this.dataGridView_Lec.AllowUserToAddRows = false;
            this.dataGridView_Lec.AllowUserToDeleteRows = false;
            this.dataGridView_Lec.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Lec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Lec.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_Lec.Name = "dataGridView_Lec";
            this.dataGridView_Lec.ReadOnly = true;
            this.dataGridView_Lec.RowHeadersWidth = 51;
            this.dataGridView_Lec.RowTemplate.Height = 24;
            this.dataGridView_Lec.Size = new System.Drawing.Size(1003, 415);
            this.dataGridView_Lec.TabIndex = 0;
            this.dataGridView_Lec.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Lec_CellContentClick);
            // 
            // fGiangVien_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 582);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.l_listObject);
            this.Controls.Add(this.l_scheduleL);
            this.Controls.Add(this.l_manageLecture);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "fGiangVien_Main";
            this.Text = "fGiangVien_Main";
            this.Load += new System.EventHandler(this.fGiangVien_Main_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lichDayBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSet3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSetBindingSource1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Lec)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem tàiKhoảnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thôngTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýSinhViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem điểmDanhSinhViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kiểmTraĐiềuKiệnDựThiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trợGiúpToolStripMenuItem;
        private System.Windows.Forms.Label l_manageLecture;
        private System.Windows.Forms.Label l_listObject;
        private System.Windows.Forms.Label l_scheduleL;
        private System.Windows.Forms.BindingSource quanLyThucHanhDataSetBindingSource;
        private QuanLyThucHanhDataSet quanLyThucHanhDataSet;
        private System.Windows.Forms.BindingSource quanLyThucHanhDataSetBindingSource1;
        private QuanLyThucHanhDataSet2TableAdapters.LichHocTableAdapter lichHocTableAdapter;
        private QuanLyThucHanhDataSet3 quanLyThucHanhDataSet3;
        private System.Windows.Forms.BindingSource lichDayBindingSource;
        private QuanLyThucHanhDataSet3TableAdapters.LichDayTableAdapter lichDayTableAdapter;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView_Lec;
    }
}