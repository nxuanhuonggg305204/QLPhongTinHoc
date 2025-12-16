namespace QuanLySinhVien_PTTKHDT
{
    partial class fDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fDangNhap));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.l_loginnane = new System.Windows.Forms.Label();
            this.tb_loginName = new System.Windows.Forms.TextBox();
            this.l_password = new System.Windows.Forms.Label();
            this.btn_login = new System.Windows.Forms.Button();
            this.tb_password = new System.Windows.Forms.TextBox();
            this.btn_exit = new System.Windows.Forms.Button();
            this.l_accountType = new System.Windows.Forms.Label();
            this.cbb_accountType = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // l_loginnane
            // 
            this.l_loginnane.AutoSize = true;
            this.l_loginnane.BackColor = System.Drawing.SystemColors.Control;
            this.l_loginnane.Location = new System.Drawing.Point(71, 162);
            this.l_loginnane.Name = "l_loginnane";
            this.l_loginnane.Size = new System.Drawing.Size(135, 22);
            this.l_loginnane.TabIndex = 0;
            this.l_loginnane.Text = "Tên đăng nhập: ";
            this.l_loginnane.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_loginName
            // 
            this.tb_loginName.Location = new System.Drawing.Point(236, 162);
            this.tb_loginName.MaxLength = 255;
            this.tb_loginName.Name = "tb_loginName";
            this.tb_loginName.Size = new System.Drawing.Size(309, 30);
            this.tb_loginName.TabIndex = 0;
            // 
            // l_password
            // 
            this.l_password.AutoSize = true;
            this.l_password.Location = new System.Drawing.Point(71, 245);
            this.l_password.Name = "l_password";
            this.l_password.Size = new System.Drawing.Size(93, 22);
            this.l_password.TabIndex = 3;
            this.l_password.Text = "Mật khẩu: ";
            // 
            // btn_login
            // 
            this.btn_login.Location = new System.Drawing.Point(145, 319);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(135, 32);
            this.btn_login.TabIndex = 2;
            this.btn_login.TabStop = false;
            this.btn_login.Text = "Đăng Nhập";
            this.btn_login.UseVisualStyleBackColor = true;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // tb_password
            // 
            this.tb_password.Location = new System.Drawing.Point(236, 245);
            this.tb_password.MaxLength = 255;
            this.tb_password.Name = "tb_password";
            this.tb_password.Size = new System.Drawing.Size(309, 30);
            this.tb_password.TabIndex = 1;
            this.tb_password.UseSystemPasswordChar = true;
            // 
            // btn_exit
            // 
            this.btn_exit.Location = new System.Drawing.Point(341, 319);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new System.Drawing.Size(135, 32);
            this.btn_exit.TabIndex = 4;
            this.btn_exit.TabStop = false;
            this.btn_exit.Text = "Thoát";
            this.btn_exit.UseVisualStyleBackColor = true;
            this.btn_exit.Click += new System.EventHandler(this.btn_exit_Click);
            // 
            // l_accountType
            // 
            this.l_accountType.AutoSize = true;
            this.l_accountType.BackColor = System.Drawing.SystemColors.Control;
            this.l_accountType.Location = new System.Drawing.Point(71, 89);
            this.l_accountType.Name = "l_accountType";
            this.l_accountType.Size = new System.Drawing.Size(138, 22);
            this.l_accountType.TabIndex = 5;
            this.l_accountType.Text = "Loại tài khoản:  ";
            // 
            // cbb_accountType
            // 
            this.cbb_accountType.FormattingEnabled = true;
            this.cbb_accountType.Items.AddRange(new object[] {
            "Admin",
            "Giang Vien",
            "Sinh Vien"});
            this.cbb_accountType.Location = new System.Drawing.Point(236, 89);
            this.cbb_accountType.Name = "cbb_accountType";
            this.cbb_accountType.Size = new System.Drawing.Size(309, 30);
            this.cbb_accountType.TabIndex = 7;
            this.cbb_accountType.SelectedIndexChanged += new System.EventHandler(this.cbb_accountType_SelectedIndexChanged);
            // 
            // fDangNhap
            // 
            this.AcceptButton = this.btn_login;
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QuanLySinhVien_PTTKHDT.Properties.Resources.background_login_new;
            this.ClientSize = new System.Drawing.Size(624, 418);
            this.Controls.Add(this.cbb_accountType);
            this.Controls.Add(this.l_accountType);
            this.Controls.Add(this.btn_exit);
            this.Controls.Add(this.tb_password);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.l_password);
            this.Controls.Add(this.tb_loginName);
            this.Controls.Add(this.l_loginnane);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "fDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Nhập";
            this.Load += new System.EventHandler(this.fDangNhap_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label l_loginnane;
        private System.Windows.Forms.TextBox tb_loginName;
        private System.Windows.Forms.Label l_password;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.TextBox tb_password;
        private System.Windows.Forms.Button btn_exit;
        private System.Windows.Forms.Label l_accountType;
        private System.Windows.Forms.ComboBox cbb_accountType;
    }
}

