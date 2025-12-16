namespace QuanLySinhVien_PTTKHDT.GUI
{
    partial class fGiangVien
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_updateLecture = new System.Windows.Forms.Button();
            this.btn_deleteLecture = new System.Windows.Forms.Button();
            this.btn_addLecture = new System.Windows.Forms.Button();
            this.dateTimePicker_lectureBirth = new System.Windows.Forms.DateTimePicker();
            this.l_lectureBirth = new System.Windows.Forms.Label();
            this.l_gender = new System.Windows.Forms.Label();
            this.tb_accountName = new System.Windows.Forms.TextBox();
            this.l_accountName = new System.Windows.Forms.Label();
            this.tb_lectureAddress = new System.Windows.Forms.TextBox();
            this.l_lectureAddress = new System.Windows.Forms.Label();
            this.tb_lectureName = new System.Windows.Forms.TextBox();
            this.l_lectureName = new System.Windows.Forms.Label();
            this.l_manageLecture = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.l_searchlecture = new System.Windows.Forms.Label();
            this.tb_searchLecture = new System.Windows.Forms.TextBox();
            this.btn_searchLecture = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.btn_updateLecture);
            this.panel1.Controls.Add(this.btn_deleteLecture);
            this.panel1.Controls.Add(this.btn_addLecture);
            this.panel1.Controls.Add(this.dateTimePicker_lectureBirth);
            this.panel1.Controls.Add(this.l_lectureBirth);
            this.panel1.Controls.Add(this.l_gender);
            this.panel1.Controls.Add(this.tb_accountName);
            this.panel1.Controls.Add(this.l_accountName);
            this.panel1.Controls.Add(this.tb_lectureAddress);
            this.panel1.Controls.Add(this.l_lectureAddress);
            this.panel1.Controls.Add(this.tb_lectureName);
            this.panel1.Controls.Add(this.l_lectureName);
            this.panel1.Controls.Add(this.l_manageLecture);
            this.panel1.Location = new System.Drawing.Point(-1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(836, 286);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btn_updateLecture
            // 
            this.btn_updateLecture.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_updateLecture.Location = new System.Drawing.Point(552, 242);
            this.btn_updateLecture.Name = "btn_updateLecture";
            this.btn_updateLecture.Size = new System.Drawing.Size(126, 35);
            this.btn_updateLecture.TabIndex = 33;
            this.btn_updateLecture.Text = "Cập nhật";
            this.btn_updateLecture.UseVisualStyleBackColor = true;
            // 
            // btn_deleteLecture
            // 
            this.btn_deleteLecture.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_deleteLecture.Location = new System.Drawing.Point(369, 242);
            this.btn_deleteLecture.Name = "btn_deleteLecture";
            this.btn_deleteLecture.Size = new System.Drawing.Size(126, 35);
            this.btn_deleteLecture.TabIndex = 32;
            this.btn_deleteLecture.Text = "Xoá";
            this.btn_deleteLecture.UseVisualStyleBackColor = true;
            // 
            // btn_addLecture
            // 
            this.btn_addLecture.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_addLecture.Location = new System.Drawing.Point(181, 242);
            this.btn_addLecture.Name = "btn_addLecture";
            this.btn_addLecture.Size = new System.Drawing.Size(126, 35);
            this.btn_addLecture.TabIndex = 31;
            this.btn_addLecture.Text = "Thêm";
            this.btn_addLecture.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker_lectureBirth
            // 
            this.dateTimePicker_lectureBirth.Location = new System.Drawing.Point(597, 129);
            this.dateTimePicker_lectureBirth.Name = "dateTimePicker_lectureBirth";
            this.dateTimePicker_lectureBirth.Size = new System.Drawing.Size(215, 22);
            this.dateTimePicker_lectureBirth.TabIndex = 30;
            // 
            // l_lectureBirth
            // 
            this.l_lectureBirth.AutoSize = true;
            this.l_lectureBirth.Location = new System.Drawing.Point(479, 134);
            this.l_lectureBirth.Name = "l_lectureBirth";
            this.l_lectureBirth.Size = new System.Drawing.Size(70, 16);
            this.l_lectureBirth.TabIndex = 27;
            this.l_lectureBirth.Text = "Ngày sinh:";
            // 
            // l_gender
            // 
            this.l_gender.AutoSize = true;
            this.l_gender.Location = new System.Drawing.Point(25, 129);
            this.l_gender.Name = "l_gender";
            this.l_gender.Size = new System.Drawing.Size(37, 16);
            this.l_gender.TabIndex = 26;
            this.l_gender.Text = "Phái:";
            // 
            // tb_accountName
            // 
            this.tb_accountName.Location = new System.Drawing.Point(597, 74);
            this.tb_accountName.MaxLength = 255;
            this.tb_accountName.Name = "tb_accountName";
            this.tb_accountName.Size = new System.Drawing.Size(215, 22);
            this.tb_accountName.TabIndex = 25;
            // 
            // l_accountName
            // 
            this.l_accountName.AutoSize = true;
            this.l_accountName.Location = new System.Drawing.Point(479, 76);
            this.l_accountName.Name = "l_accountName";
            this.l_accountName.Size = new System.Drawing.Size(91, 16);
            this.l_accountName.TabIndex = 24;
            this.l_accountName.Text = "Tên tài khoản:";
            // 
            // tb_lectureAddress
            // 
            this.tb_lectureAddress.Location = new System.Drawing.Point(129, 188);
            this.tb_lectureAddress.Name = "tb_lectureAddress";
            this.tb_lectureAddress.Size = new System.Drawing.Size(470, 22);
            this.tb_lectureAddress.TabIndex = 23;
            // 
            // l_lectureAddress
            // 
            this.l_lectureAddress.AutoSize = true;
            this.l_lectureAddress.Location = new System.Drawing.Point(24, 188);
            this.l_lectureAddress.Name = "l_lectureAddress";
            this.l_lectureAddress.Size = new System.Drawing.Size(50, 16);
            this.l_lectureAddress.TabIndex = 22;
            this.l_lectureAddress.Text = "Địa chỉ:";
            // 
            // tb_lectureName
            // 
            this.tb_lectureName.Location = new System.Drawing.Point(129, 74);
            this.tb_lectureName.MaxLength = 255;
            this.tb_lectureName.Name = "tb_lectureName";
            this.tb_lectureName.Size = new System.Drawing.Size(272, 22);
            this.tb_lectureName.TabIndex = 19;
            // 
            // l_lectureName
            // 
            this.l_lectureName.AutoSize = true;
            this.l_lectureName.Location = new System.Drawing.Point(24, 74);
            this.l_lectureName.Name = "l_lectureName";
            this.l_lectureName.Size = new System.Drawing.Size(99, 16);
            this.l_lectureName.TabIndex = 18;
            this.l_lectureName.Text = "Tên giảng viên:";
            // 
            // l_manageLecture
            // 
            this.l_manageLecture.AutoSize = true;
            this.l_manageLecture.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_manageLecture.Location = new System.Drawing.Point(317, 23);
            this.l_manageLecture.Name = "l_manageLecture";
            this.l_manageLecture.Size = new System.Drawing.Size(204, 26);
            this.l_manageLecture.TabIndex = 17;
            this.l_manageLecture.Text = "Quản Lý Giảng Viên";
            this.l_manageLecture.Click += new System.EventHandler(this.l_manageLecture_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(-1, 357);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(836, 287);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column7,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(836, 287);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.TabStop = false;
            // 
            // l_searchlecture
            // 
            this.l_searchlecture.AutoSize = true;
            this.l_searchlecture.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_searchlecture.Location = new System.Drawing.Point(12, 307);
            this.l_searchlecture.Name = "l_searchlecture";
            this.l_searchlecture.Size = new System.Drawing.Size(243, 22);
            this.l_searchlecture.TabIndex = 34;
            this.l_searchlecture.Text = "Tìm kiếm theo mã giảng viên:";
            // 
            // tb_searchLecture
            // 
            this.tb_searchLecture.Location = new System.Drawing.Point(300, 307);
            this.tb_searchLecture.MaxLength = 255;
            this.tb_searchLecture.Name = "tb_searchLecture";
            this.tb_searchLecture.Size = new System.Drawing.Size(272, 22);
            this.tb_searchLecture.TabIndex = 37;
            // 
            // btn_searchLecture
            // 
            this.btn_searchLecture.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_searchLecture.Location = new System.Drawing.Point(624, 303);
            this.btn_searchLecture.Name = "btn_searchLecture";
            this.btn_searchLecture.Size = new System.Drawing.Size(126, 31);
            this.btn_searchLecture.TabIndex = 39;
            this.btn_searchLecture.Text = "Tìm kiếm";
            this.btn_searchLecture.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(129, 129);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(272, 24);
            this.comboBox1.TabIndex = 34;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "STT";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 50;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "TÊN TÀI KHOẢN";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 165;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "TÊN GIẢNG VIÊN";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 165;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "PHÁI";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "NGÀY SINH";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 150;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "ĐỊA CHỈ";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 155;
            // 
            // fGiangVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 644);
            this.Controls.Add(this.tb_searchLecture);
            this.Controls.Add(this.btn_searchLecture);
            this.Controls.Add(this.l_searchlecture);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "fGiangVien";
            this.Text = "fGiangVien";
            this.Load += new System.EventHandler(this.fGiangVien_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_updateLecture;
        private System.Windows.Forms.Button btn_deleteLecture;
        private System.Windows.Forms.Button btn_addLecture;
        private System.Windows.Forms.DateTimePicker dateTimePicker_lectureBirth;
        private System.Windows.Forms.Label l_lectureBirth;
        private System.Windows.Forms.Label l_gender;
        private System.Windows.Forms.TextBox tb_accountName;
        private System.Windows.Forms.Label l_accountName;
        private System.Windows.Forms.TextBox tb_lectureAddress;
        private System.Windows.Forms.Label l_lectureAddress;
        private System.Windows.Forms.TextBox tb_lectureName;
        private System.Windows.Forms.Label l_lectureName;
        private System.Windows.Forms.Label l_manageLecture;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label l_searchlecture;
        private System.Windows.Forms.TextBox tb_searchLecture;
        private System.Windows.Forms.Button btn_searchLecture;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
    }
}