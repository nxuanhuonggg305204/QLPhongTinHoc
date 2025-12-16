namespace QuanLySinhVien_PTTKHDT.GUI
{
    partial class fKiemTraDKDuThi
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
            this.l_manageLecture = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.btn_search = new System.Windows.Forms.Button();
            this.cb_Khoa = new System.Windows.Forms.ComboBox();
            this.l_khoa = new System.Windows.Forms.Label();
            this.cb_HPid = new System.Windows.Forms.ComboBox();
            this.l_MHid = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.l_HPinfo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // l_manageLecture
            // 
            this.l_manageLecture.AutoSize = true;
            this.l_manageLecture.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_manageLecture.Location = new System.Drawing.Point(358, 28);
            this.l_manageLecture.Name = "l_manageLecture";
            this.l_manageLecture.Size = new System.Drawing.Size(272, 26);
            this.l_manageLecture.TabIndex = 18;
            this.l_manageLecture.Text = "Kiểm Tra Điều Kiện Dự Thi";
            //this.l_manageLecture.Click += new System.EventHandler(this.l_manageLecture_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_Back);
            this.panel1.Controls.Add(this.btn_search);
            this.panel1.Controls.Add(this.cb_Khoa);
            this.panel1.Controls.Add(this.l_khoa);
            this.panel1.Controls.Add(this.cb_HPid);
            this.panel1.Controls.Add(this.l_MHid);
            this.panel1.Location = new System.Drawing.Point(101, 71);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(796, 107);
            this.panel1.TabIndex = 19;
            // 
            // btn_Back
            // 
            this.btn_Back.Location = new System.Drawing.Point(667, 41);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(110, 37);
            this.btn_Back.TabIndex = 5;
            this.btn_Back.Text = "Quay về";
            this.btn_Back.UseVisualStyleBackColor = true;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(533, 41);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(110, 37);
            this.btn_search.TabIndex = 4;
            this.btn_search.Text = "Tìm kiếm";
            this.btn_search.UseVisualStyleBackColor = true;
            // 
            // cb_Khoa
            // 
            this.cb_Khoa.FormattingEnabled = true;
            this.cb_Khoa.Items.AddRange(new object[] {
            "LH001",
            "LH002",
            "LH003",
            "LH004",
            "LH005"});
            this.cb_Khoa.Location = new System.Drawing.Point(200, 20);
            this.cb_Khoa.Name = "cb_Khoa";
            this.cb_Khoa.Size = new System.Drawing.Size(277, 24);
            this.cb_Khoa.TabIndex = 3;
            //this.cb_Khoa.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // l_khoa
            // 
            this.l_khoa.AutoSize = true;
            this.l_khoa.Location = new System.Drawing.Point(35, 20);
            this.l_khoa.Name = "l_khoa";
            this.l_khoa.Size = new System.Drawing.Size(48, 16);
            this.l_khoa.TabIndex = 2;
            this.l_khoa.Text = "Mã lớp";
            //this.l_khoa.Click += new System.EventHandler(this.label2_Click);
            // 
            // cb_HPid
            // 
            this.cb_HPid.FormattingEnabled = true;
            this.cb_HPid.Items.AddRange(new object[] {
            "MT001",
            "MT002",
            "MT003",
            "MT004",
            "MT005"});
            this.cb_HPid.Location = new System.Drawing.Point(200, 62);
            this.cb_HPid.Name = "cb_HPid";
            this.cb_HPid.Size = new System.Drawing.Size(277, 24);
            this.cb_HPid.TabIndex = 1;
            // 
            // l_MHid
            // 
            this.l_MHid.AutoSize = true;
            this.l_MHid.Location = new System.Drawing.Point(35, 62);
            this.l_MHid.Name = "l_MHid";
            this.l_MHid.Size = new System.Drawing.Size(80, 16);
            this.l_MHid.TabIndex = 0;
            this.l_MHid.Text = "Mã môn học";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(27, 234);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(947, 372);
            this.panel2.TabIndex = 20;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.Column1,
            this.Column3,
            this.Column2,
            this.Column4});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(947, 372);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.TabStop = false;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // STT
            // 
            this.STT.HeaderText = "STT";
            this.STT.MinimumWidth = 6;
            this.STT.Name = "STT";
            this.STT.ReadOnly = true;
            this.STT.Width = 80;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "KHOÁ HỌC";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 160;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "MÃ MÔN HỌC";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 160;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "LỚP HỌC PHẦN";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 160;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "SỐ LƯỢNG SV";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 160;
            // 
            // l_HPinfo
            // 
            this.l_HPinfo.AutoSize = true;
            this.l_HPinfo.Location = new System.Drawing.Point(12, 204);
            this.l_HPinfo.Name = "l_HPinfo";
            this.l_HPinfo.Size = new System.Drawing.Size(216, 16);
            this.l_HPinfo.TabIndex = 21;
            this.l_HPinfo.Text = "THÔNG TIN CÁC LỚP HỌC PHẦN:";
            // 
            // fKiemTraDKDuThi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1007, 618);
            this.Controls.Add(this.l_HPinfo);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.l_manageLecture);
            this.Name = "fKiemTraDKDuThi";
            this.Text = " fKiemTraDKDuThi";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label l_manageLecture;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label l_MHid;
        private System.Windows.Forms.ComboBox cb_HPid;
        private System.Windows.Forms.ComboBox cb_Khoa;
        private System.Windows.Forms.Label l_khoa;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.Label l_HPinfo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
    }
}