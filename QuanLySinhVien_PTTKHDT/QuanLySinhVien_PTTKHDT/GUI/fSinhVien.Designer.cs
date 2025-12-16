namespace QuanLySinhVien_PTTKHDT.GUI
{
    partial class fSinhVien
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.btn_updateStudent = new System.Windows.Forms.Button();
            this.btn_deleteStudent = new System.Windows.Forms.Button();
            this.btn_addStudent = new System.Windows.Forms.Button();
            this.dateTimePicker_student = new System.Windows.Forms.DateTimePicker();
            this.l_studentBirth = new System.Windows.Forms.Label();
            this.l_studentGender = new System.Windows.Forms.Label();
            this.tb_studentAccountName = new System.Windows.Forms.TextBox();
            this.l_studentAccountName = new System.Windows.Forms.Label();
            this.tb_studentAddress = new System.Windows.Forms.TextBox();
            this.l_studentAddress = new System.Windows.Forms.Label();
            this.tb_studentName = new System.Windows.Forms.TextBox();
            this.l_studentName = new System.Windows.Forms.Label();
            this.l_manageStudent = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dataGridView_taiKhoan = new System.Windows.Forms.DataGridView();
            this.btn_searchStudent = new System.Windows.Forms.Button();
            this.l_searchStudent = new System.Windows.Forms.Label();
            this.tb_searchStudent = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2_S = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3_S = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4_S = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5_S = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6_S = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_taiKhoan)).BeginInit();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.comboBox1);
            this.panel3.Controls.Add(this.btn_updateStudent);
            this.panel3.Controls.Add(this.btn_deleteStudent);
            this.panel3.Controls.Add(this.btn_addStudent);
            this.panel3.Controls.Add(this.dateTimePicker_student);
            this.panel3.Controls.Add(this.l_studentBirth);
            this.panel3.Controls.Add(this.l_studentGender);
            this.panel3.Controls.Add(this.tb_studentAccountName);
            this.panel3.Controls.Add(this.l_studentAccountName);
            this.panel3.Controls.Add(this.tb_studentAddress);
            this.panel3.Controls.Add(this.l_studentAddress);
            this.panel3.Controls.Add(this.tb_studentName);
            this.panel3.Controls.Add(this.l_studentName);
            this.panel3.Controls.Add(this.l_manageStudent);
            this.panel3.Location = new System.Drawing.Point(3, 1);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(836, 279);
            this.panel3.TabIndex = 0;
            // 
            // btn_updateStudent
            // 
            this.btn_updateStudent.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_updateStudent.Location = new System.Drawing.Point(541, 232);
            this.btn_updateStudent.Name = "btn_updateStudent";
            this.btn_updateStudent.Size = new System.Drawing.Size(126, 35);
            this.btn_updateStudent.TabIndex = 16;
            this.btn_updateStudent.Text = "Cập nhật";
            this.btn_updateStudent.UseVisualStyleBackColor = true;
            // 
            // btn_deleteStudent
            // 
            this.btn_deleteStudent.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_deleteStudent.Location = new System.Drawing.Point(358, 232);
            this.btn_deleteStudent.Name = "btn_deleteStudent";
            this.btn_deleteStudent.Size = new System.Drawing.Size(126, 35);
            this.btn_deleteStudent.TabIndex = 15;
            this.btn_deleteStudent.Text = "Xoá";
            this.btn_deleteStudent.UseVisualStyleBackColor = true;
            // 
            // btn_addStudent
            // 
            this.btn_addStudent.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_addStudent.Location = new System.Drawing.Point(170, 232);
            this.btn_addStudent.Name = "btn_addStudent";
            this.btn_addStudent.Size = new System.Drawing.Size(126, 35);
            this.btn_addStudent.TabIndex = 14;
            this.btn_addStudent.Text = "Thêm";
            this.btn_addStudent.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker_student
            // 
            this.dateTimePicker_student.Location = new System.Drawing.Point(596, 125);
            this.dateTimePicker_student.Name = "dateTimePicker_student";
            this.dateTimePicker_student.Size = new System.Drawing.Size(215, 22);
            this.dateTimePicker_student.TabIndex = 13;
            // 
            // l_studentBirth
            // 
            this.l_studentBirth.AutoSize = true;
            this.l_studentBirth.Location = new System.Drawing.Point(476, 128);
            this.l_studentBirth.Name = "l_studentBirth";
            this.l_studentBirth.Size = new System.Drawing.Size(70, 16);
            this.l_studentBirth.TabIndex = 10;
            this.l_studentBirth.Text = "Ngày sinh:";
            // 
            // l_studentGender
            // 
            this.l_studentGender.AutoSize = true;
            this.l_studentGender.Location = new System.Drawing.Point(26, 125);
            this.l_studentGender.Name = "l_studentGender";
            this.l_studentGender.Size = new System.Drawing.Size(37, 16);
            this.l_studentGender.TabIndex = 9;
            this.l_studentGender.Text = "Phái:";
            // 
            // tb_studentAccountName
            // 
            this.tb_studentAccountName.Location = new System.Drawing.Point(596, 65);
            this.tb_studentAccountName.MaxLength = 255;
            this.tb_studentAccountName.Name = "tb_studentAccountName";
            this.tb_studentAccountName.Size = new System.Drawing.Size(215, 22);
            this.tb_studentAccountName.TabIndex = 8;
            // 
            // l_studentAccountName
            // 
            this.l_studentAccountName.AutoSize = true;
            this.l_studentAccountName.Location = new System.Drawing.Point(476, 68);
            this.l_studentAccountName.Name = "l_studentAccountName";
            this.l_studentAccountName.Size = new System.Drawing.Size(91, 16);
            this.l_studentAccountName.TabIndex = 7;
            this.l_studentAccountName.Text = "Tên tài khoản:";
            // 
            // tb_studentAddress
            // 
            this.tb_studentAddress.Location = new System.Drawing.Point(118, 182);
            this.tb_studentAddress.Name = "tb_studentAddress";
            this.tb_studentAddress.Size = new System.Drawing.Size(487, 22);
            this.tb_studentAddress.TabIndex = 6;
            // 
            // l_studentAddress
            // 
            this.l_studentAddress.AutoSize = true;
            this.l_studentAddress.Location = new System.Drawing.Point(23, 182);
            this.l_studentAddress.Name = "l_studentAddress";
            this.l_studentAddress.Size = new System.Drawing.Size(50, 16);
            this.l_studentAddress.TabIndex = 5;
            this.l_studentAddress.Text = "Địa chỉ:";
            // 
            // tb_studentName
            // 
            this.tb_studentName.Location = new System.Drawing.Point(118, 68);
            this.tb_studentName.MaxLength = 255;
            this.tb_studentName.Name = "tb_studentName";
            this.tb_studentName.Size = new System.Drawing.Size(272, 22);
            this.tb_studentName.TabIndex = 2;
            // 
            // l_studentName
            // 
            this.l_studentName.AutoSize = true;
            this.l_studentName.Location = new System.Drawing.Point(23, 68);
            this.l_studentName.Name = "l_studentName";
            this.l_studentName.Size = new System.Drawing.Size(89, 16);
            this.l_studentName.TabIndex = 1;
            this.l_studentName.Text = "Tên sinh viên:";
            // 
            // l_manageStudent
            // 
            this.l_manageStudent.AutoSize = true;
            this.l_manageStudent.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_manageStudent.Location = new System.Drawing.Point(316, 17);
            this.l_manageStudent.Name = "l_manageStudent";
            this.l_manageStudent.Size = new System.Drawing.Size(192, 26);
            this.l_manageStudent.TabIndex = 0;
            this.l_manageStudent.Text = "Quản Lý Sinh Viên";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dataGridView_taiKhoan);
            this.panel4.Location = new System.Drawing.Point(3, 364);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(836, 303);
            this.panel4.TabIndex = 1;
            // 
            // dataGridView_taiKhoan
            // 
            this.dataGridView_taiKhoan.AllowUserToAddRows = false;
            this.dataGridView_taiKhoan.AllowUserToDeleteRows = false;
            this.dataGridView_taiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_taiKhoan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column11,
            this.Column2_S,
            this.Column3_S,
            this.Column4_S,
            this.Column5_S,
            this.Column6_S});
            this.dataGridView_taiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_taiKhoan.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_taiKhoan.MultiSelect = false;
            this.dataGridView_taiKhoan.Name = "dataGridView_taiKhoan";
            this.dataGridView_taiKhoan.ReadOnly = true;
            this.dataGridView_taiKhoan.RowHeadersVisible = false;
            this.dataGridView_taiKhoan.RowHeadersWidth = 51;
            this.dataGridView_taiKhoan.RowTemplate.Height = 30;
            this.dataGridView_taiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_taiKhoan.Size = new System.Drawing.Size(836, 303);
            this.dataGridView_taiKhoan.TabIndex = 2;
            this.dataGridView_taiKhoan.TabStop = false;
            // 
            // btn_searchStudent
            // 
            this.btn_searchStudent.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_searchStudent.Location = new System.Drawing.Point(663, 306);
            this.btn_searchStudent.Name = "btn_searchStudent";
            this.btn_searchStudent.Size = new System.Drawing.Size(126, 31);
            this.btn_searchStudent.TabIndex = 35;
            this.btn_searchStudent.Text = "Tìm kiếm";
            this.btn_searchStudent.UseVisualStyleBackColor = true;
            // 
            // l_searchStudent
            // 
            this.l_searchStudent.AutoSize = true;
            this.l_searchStudent.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_searchStudent.Location = new System.Drawing.Point(25, 310);
            this.l_searchStudent.Name = "l_searchStudent";
            this.l_searchStudent.Size = new System.Drawing.Size(233, 22);
            this.l_searchStudent.TabIndex = 17;
            this.l_searchStudent.Text = "Tìm kiếm theo mã sinh viên:";
            // 
            // tb_searchStudent
            // 
            this.tb_searchStudent.Location = new System.Drawing.Point(324, 311);
            this.tb_searchStudent.MaxLength = 255;
            this.tb_searchStudent.Name = "tb_searchStudent";
            this.tb_searchStudent.Size = new System.Drawing.Size(272, 22);
            this.tb_searchStudent.TabIndex = 17;
            this.tb_searchStudent.TabStop = false;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Nu",
            "Nam"});
            this.comboBox1.Location = new System.Drawing.Point(118, 122);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(272, 24);
            this.comboBox1.TabIndex = 18;
            // 
            // Column11
            // 
            this.Column11.HeaderText = "STT";
            this.Column11.MinimumWidth = 6;
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.Width = 60;
            // 
            // Column2_S
            // 
            this.Column2_S.HeaderText = "TÊN TÀI KHOẢN";
            this.Column2_S.MinimumWidth = 6;
            this.Column2_S.Name = "Column2_S";
            this.Column2_S.ReadOnly = true;
            this.Column2_S.Width = 165;
            // 
            // Column3_S
            // 
            this.Column3_S.HeaderText = "TÊN SINH VIÊN";
            this.Column3_S.MinimumWidth = 6;
            this.Column3_S.Name = "Column3_S";
            this.Column3_S.ReadOnly = true;
            this.Column3_S.Width = 165;
            // 
            // Column4_S
            // 
            this.Column4_S.HeaderText = "PHÁI";
            this.Column4_S.MinimumWidth = 6;
            this.Column4_S.Name = "Column4_S";
            this.Column4_S.ReadOnly = true;
            this.Column4_S.Width = 125;
            // 
            // Column5_S
            // 
            this.Column5_S.HeaderText = "NGÀY SINH";
            this.Column5_S.MinimumWidth = 6;
            this.Column5_S.Name = "Column5_S";
            this.Column5_S.ReadOnly = true;
            this.Column5_S.Width = 150;
            // 
            // Column6_S
            // 
            this.Column6_S.HeaderText = "ĐỊA CHỈ";
            this.Column6_S.MinimumWidth = 6;
            this.Column6_S.Name = "Column6_S";
            this.Column6_S.ReadOnly = true;
            this.Column6_S.Width = 155;
            // 
            // fSinhVien
            // 
            this.ClientSize = new System.Drawing.Size(840, 664);
            this.Controls.Add(this.tb_searchStudent);
            this.Controls.Add(this.l_searchStudent);
            this.Controls.Add(this.btn_searchStudent);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Name = "fSinhVien";
            this.Text = "fSinhVien";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_taiKhoan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label l_lectureName;
        private System.Windows.Forms.Label l_manageLecture;
        private System.Windows.Forms.TextBox tb_lectureName;
        private System.Windows.Forms.TextBox tb_lectureID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_accountName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_lectureAdrress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_addLecture;
        private System.Windows.Forms.Button btn_deleteLecture;
        private System.Windows.Forms.Button btn_updateLecture;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label l_manageStudent;
        private System.Windows.Forms.TextBox tb_studentName;
        private System.Windows.Forms.Label l_studentName;
        private System.Windows.Forms.TextBox tb_studentAddress;
        private System.Windows.Forms.Label l_studentAddress;
        private System.Windows.Forms.TextBox tb_studentAccountName;
        private System.Windows.Forms.Label l_studentAccountName;
        private System.Windows.Forms.Label l_studentBirth;
        private System.Windows.Forms.Label l_studentGender;
        private System.Windows.Forms.Button btn_addStudent;
        private System.Windows.Forms.DateTimePicker dateTimePicker_student;
        private System.Windows.Forms.Button btn_updateStudent;
        private System.Windows.Forms.Button btn_deleteStudent;
        private System.Windows.Forms.DataGridView dataGridView_taiKhoan;
        private System.Windows.Forms.Button btn_searchStudent;
        private System.Windows.Forms.Label l_searchStudent;
        private System.Windows.Forms.TextBox tb_searchStudent;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2_S;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3_S;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4_S;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5_S;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6_S;
    }
}