namespace QuanLySinhVien_PTTKHDT.GUI
{
    partial class fSinhVien_Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        /// 
        //?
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
            this.tàiKhoảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thôngTinCáNhânToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trợGiúpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.l_scheduleS = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView_S = new System.Windows.Forms.DataGridView();
            this.lichHocBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quanLyThucHanhDataSet2 = new QuanLySinhVien_PTTKHDT.QuanLyThucHanhDataSet2();
            this.l_listObject = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_S)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lichHocBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tàiKhoảnToolStripMenuItem,
            this.trợGiúpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1048, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tàiKhoảnToolStripMenuItem
            // 
            this.tàiKhoảnToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thôngTinCáNhânToolStripMenuItem,
            this.đăngXuấtToolStripMenuItem});
            this.tàiKhoảnToolStripMenuItem.Name = "tàiKhoảnToolStripMenuItem";
            this.tàiKhoảnToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.tàiKhoảnToolStripMenuItem.Text = "Tài khoản";
            // 
            // thôngTinCáNhânToolStripMenuItem
            // 
            this.thôngTinCáNhânToolStripMenuItem.Name = "thôngTinCáNhânToolStripMenuItem";
            this.thôngTinCáNhânToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.thôngTinCáNhânToolStripMenuItem.Text = "Thông tin cá nhân";
            this.thôngTinCáNhânToolStripMenuItem.Click += new System.EventHandler(this.thôngTinCáNhânToolStripMenuItem_Click);
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // trợGiúpToolStripMenuItem
            // 
            this.trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            this.trợGiúpToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // l_scheduleS
            // 
            this.l_scheduleS.AutoSize = true;
            this.l_scheduleS.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_scheduleS.Location = new System.Drawing.Point(449, 42);
            this.l_scheduleS.Name = "l_scheduleS";
            this.l_scheduleS.Size = new System.Drawing.Size(117, 33);
            this.l_scheduleS.TabIndex = 1;
            this.l_scheduleS.Text = "Lịch Học";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView_S);
            this.panel1.Location = new System.Drawing.Point(26, 134);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(993, 415);
            this.panel1.TabIndex = 2;
            // 
            // dataGridView_S
            // 
            this.dataGridView_S.AllowUserToAddRows = false;
            this.dataGridView_S.AllowUserToDeleteRows = false;
            this.dataGridView_S.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_S.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_S.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_S.MultiSelect = false;
            this.dataGridView_S.Name = "dataGridView_S";
            this.dataGridView_S.ReadOnly = true;
            this.dataGridView_S.RowHeadersWidth = 51;
            this.dataGridView_S.RowTemplate.Height = 24;
            this.dataGridView_S.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_S.Size = new System.Drawing.Size(993, 415);
            this.dataGridView_S.TabIndex = 1;
            this.dataGridView_S.TabStop = false;
            this.dataGridView_S.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_S_CellContentClick);
            // 
            // lichHocBindingSource
            // 
            this.lichHocBindingSource.DataMember = "LichHoc";
            this.lichHocBindingSource.DataSource = this.quanLyThucHanhDataSet2;
            // 
            // quanLyThucHanhDataSet2
            // 
            this.quanLyThucHanhDataSet2.DataSetName = "QuanLyThucHanhDataSet2";
            this.quanLyThucHanhDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // l_listObject
            // 
            this.l_listObject.AutoSize = true;
            this.l_listObject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_listObject.Location = new System.Drawing.Point(13, 93);
            this.l_listObject.Name = "l_listObject";
            this.l_listObject.Size = new System.Drawing.Size(180, 22);
            this.l_listObject.TabIndex = 3;
            this.l_listObject.Text = "Danh Sách Môn Học:";
            // 
            // fSinhVien_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 561);
            this.Controls.Add(this.l_listObject);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.l_scheduleS);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "fSinhVien_Main";
            this.Text = "Trang chủ";
            this.Load += new System.EventHandler(this.fSinhVien_Main_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_S)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lichHocBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quanLyThucHanhDataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tàiKhoảnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thôngTinCáNhânToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trợGiúpToolStripMenuItem;
        private System.Windows.Forms.Label l_scheduleS;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView_S;
        private System.Windows.Forms.Label l_listObject;
        private System.Windows.Forms.BindingSource lichHocBindingSource;
        private QuanLyThucHanhDataSet2 quanLyThucHanhDataSet2;
    }
}