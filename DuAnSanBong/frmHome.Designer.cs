namespace DuAnSanBong
{
    partial class frmHome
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
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.pnlDiChuyen = new System.Windows.Forms.Panel();
            this.btnTinhLuong = new Guna.UI2.WinForms.Guna2Button();
            this.btnGiaiDau = new Guna.UI2.WinForms.Guna2Button();
            this.btnLichSan = new Guna.UI2.WinForms.Guna2Button();
            this.btnDatNuoc = new Guna.UI2.WinForms.Guna2Button();
            this.btnDatSan = new Guna.UI2.WinForms.Guna2Button();
            this.btnTaiKhoang = new System.Windows.Forms.Button();
            this.pnlHienThi = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlMenu.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlMenu.Controls.Add(this.pnlDiChuyen);
            this.pnlMenu.Controls.Add(this.btnTinhLuong);
            this.pnlMenu.Controls.Add(this.btnGiaiDau);
            this.pnlMenu.Controls.Add(this.btnLichSan);
            this.pnlMenu.Controls.Add(this.btnDatNuoc);
            this.pnlMenu.Controls.Add(this.btnDatSan);
            this.pnlMenu.Controls.Add(this.btnTaiKhoang);
            this.pnlMenu.Location = new System.Drawing.Point(29, -1);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(971, 117);
            this.pnlMenu.TabIndex = 2;
            this.pnlMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMenu_Paint);
            // 
            // pnlDiChuyen
            // 
            this.pnlDiChuyen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pnlDiChuyen.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDiChuyen.Location = new System.Drawing.Point(39, 94);
            this.pnlDiChuyen.Name = "pnlDiChuyen";
            this.pnlDiChuyen.Size = new System.Drawing.Size(127, 10);
            this.pnlDiChuyen.TabIndex = 2;
            this.pnlDiChuyen.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDiChuyen_Paint);
            // 
            // btnTinhLuong
            // 
            this.btnTinhLuong.BorderRadius = 18;
            this.btnTinhLuong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTinhLuong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTinhLuong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTinhLuong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTinhLuong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTinhLuong.ForeColor = System.Drawing.Color.White;
            this.btnTinhLuong.Location = new System.Drawing.Point(684, 20);
            this.btnTinhLuong.Name = "btnTinhLuong";
            this.btnTinhLuong.Size = new System.Drawing.Size(119, 68);
            this.btnTinhLuong.TabIndex = 0;
            this.btnTinhLuong.Text = "Tính lương";
            this.btnTinhLuong.Click += new System.EventHandler(this.btnTinhLuong_Click);
            // 
            // btnGiaiDau
            // 
            this.btnGiaiDau.BorderRadius = 18;
            this.btnGiaiDau.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnGiaiDau.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGiaiDau.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGiaiDau.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGiaiDau.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGiaiDau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGiaiDau.ForeColor = System.Drawing.Color.White;
            this.btnGiaiDau.Location = new System.Drawing.Point(526, 20);
            this.btnGiaiDau.Name = "btnGiaiDau";
            this.btnGiaiDau.Size = new System.Drawing.Size(119, 68);
            this.btnGiaiDau.TabIndex = 0;
            this.btnGiaiDau.Text = "Giải Đấu";
            // 
            // btnLichSan
            // 
            this.btnLichSan.BorderRadius = 18;
            this.btnLichSan.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnLichSan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLichSan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLichSan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLichSan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLichSan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLichSan.ForeColor = System.Drawing.Color.White;
            this.btnLichSan.Location = new System.Drawing.Point(367, 20);
            this.btnLichSan.Name = "btnLichSan";
            this.btnLichSan.Size = new System.Drawing.Size(119, 68);
            this.btnLichSan.TabIndex = 0;
            this.btnLichSan.Text = "Lịch Sân";
            this.btnLichSan.Click += new System.EventHandler(this.btnLichSan_Click);
            // 
            // btnDatNuoc
            // 
            this.btnDatNuoc.BorderRadius = 18;
            this.btnDatNuoc.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDatNuoc.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDatNuoc.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDatNuoc.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDatNuoc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDatNuoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDatNuoc.ForeColor = System.Drawing.Color.White;
            this.btnDatNuoc.Location = new System.Drawing.Point(209, 20);
            this.btnDatNuoc.Name = "btnDatNuoc";
            this.btnDatNuoc.Size = new System.Drawing.Size(119, 68);
            this.btnDatNuoc.TabIndex = 0;
            this.btnDatNuoc.Text = "Đặt Nước";
            this.btnDatNuoc.Click += new System.EventHandler(this.btnDatNuoc_Click);
            // 
            // btnDatSan
            // 
            this.btnDatSan.BorderRadius = 18;
            this.btnDatSan.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDatSan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDatSan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDatSan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDatSan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDatSan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDatSan.ForeColor = System.Drawing.Color.White;
            this.btnDatSan.Location = new System.Drawing.Point(39, 20);
            this.btnDatSan.Name = "btnDatSan";
            this.btnDatSan.Size = new System.Drawing.Size(119, 68);
            this.btnDatSan.TabIndex = 0;
            this.btnDatSan.Text = "Đặt Sân";
            this.btnDatSan.Click += new System.EventHandler(this.btnDatSan_Click);
            // 
            // btnTaiKhoang
            // 
            this.btnTaiKhoang.Location = new System.Drawing.Point(848, 20);
            this.btnTaiKhoang.Name = "btnTaiKhoang";
            this.btnTaiKhoang.Size = new System.Drawing.Size(116, 72);
            this.btnTaiKhoang.TabIndex = 1;
            this.btnTaiKhoang.Text = "Tài Khoảng AD";
            this.btnTaiKhoang.UseVisualStyleBackColor = true;
            // 
            // pnlHienThi
            // 
            this.pnlHienThi.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlHienThi.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlHienThi.Location = new System.Drawing.Point(12, 133);
            this.pnlHienThi.Name = "pnlHienThi";
            this.pnlHienThi.Size = new System.Drawing.Size(1003, 434);
            this.pnlHienThi.TabIndex = 3;
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DuAnSanBong.Properties.Resources.istockphoto_535983237_612x612;
            this.ClientSize = new System.Drawing.Size(1029, 579);
            this.Controls.Add(this.pnlHienThi);
            this.Controls.Add(this.pnlMenu);
            this.Name = "frmHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmHome_Load);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnTaiKhoang;
        private System.Windows.Forms.Panel pnlHienThi;
        private Guna.UI2.WinForms.Guna2Button btnDatSan;
        private Guna.UI2.WinForms.Guna2Button btnTinhLuong;
        private System.Windows.Forms.Panel pnlDiChuyen;
        private Guna.UI2.WinForms.Guna2Button btnDatNuoc;
        private Guna.UI2.WinForms.Guna2Button btnLichSan;
        private Guna.UI2.WinForms.Guna2Button btnGiaiDau;
    }
}

