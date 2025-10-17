namespace DuAnSanBong
{
    partial class frmDatSan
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
            this.cmbPhutDa = new System.Windows.Forms.ComboBox();
            this.cmbGioDa = new System.Windows.Forms.ComboBox();
            this.btnDatSua = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbSanSo = new System.Windows.Forms.ComboBox();
            this.cmbLoaiSan = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.dgvDatSan = new System.Windows.Forms.DataGridView();
            this.colMaDatSan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNguoiDat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiSan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSanSo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGIoDa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbGioTra = new System.Windows.Forms.ComboBox();
            this.cmbPhutTra = new System.Windows.Forms.ComboBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtTenNguoiDat = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatSan)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbPhutDa
            // 
            this.cmbPhutDa.FormattingEnabled = true;
            this.cmbPhutDa.Location = new System.Drawing.Point(229, 238);
            this.cmbPhutDa.Name = "cmbPhutDa";
            this.cmbPhutDa.Size = new System.Drawing.Size(73, 24);
            this.cmbPhutDa.TabIndex = 24;
            // 
            // cmbGioDa
            // 
            this.cmbGioDa.FormattingEnabled = true;
            this.cmbGioDa.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cmbGioDa.Location = new System.Drawing.Point(133, 238);
            this.cmbGioDa.Name = "cmbGioDa";
            this.cmbGioDa.Size = new System.Drawing.Size(56, 24);
            this.cmbGioDa.TabIndex = 23;
            // 
            // btnDatSua
            // 
            this.btnDatSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatSua.Location = new System.Drawing.Point(51, 398);
            this.btnDatSua.Name = "btnDatSua";
            this.btnDatSua.Size = new System.Drawing.Size(127, 60);
            this.btnDatSua.TabIndex = 22;
            this.btnDatSua.Text = "Đặt/Sửa sân";
            this.btnDatSua.UseVisualStyleBackColor = true;
            this.btnDatSua.Click += new System.EventHandler(this.btnDatSua_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(317, 246);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 16);
            this.label6.TabIndex = 20;
            this.label6.Text = "Phút";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(195, 246);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(28, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "Giờ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(58, 246);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 19;
            this.label4.Text = "Giờ đá";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(65, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Ngày";
            // 
            // cmbSanSo
            // 
            this.cmbSanSo.FormattingEnabled = true;
            this.cmbSanSo.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cmbSanSo.Location = new System.Drawing.Point(123, 124);
            this.cmbSanSo.Name = "cmbSanSo";
            this.cmbSanSo.Size = new System.Drawing.Size(121, 24);
            this.cmbSanSo.TabIndex = 17;
            // 
            // cmbLoaiSan
            // 
            this.cmbLoaiSan.FormattingEnabled = true;
            this.cmbLoaiSan.Items.AddRange(new object[] {
            "5",
            "7",
            "11"});
            this.cmbLoaiSan.Location = new System.Drawing.Point(123, 81);
            this.cmbLoaiSan.Name = "cmbLoaiSan";
            this.cmbLoaiSan.Size = new System.Drawing.Size(121, 24);
            this.cmbLoaiSan.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 16);
            this.label2.TabIndex = 15;
            this.label2.Text = "Thời gian đá";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 132);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 16);
            this.label8.TabIndex = 12;
            this.label8.Text = "Sân số";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 84);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 16);
            this.label10.TabIndex = 14;
            this.label10.Text = "Loại sân";
            // 
            // dtpNgay
            // 
            this.dtpNgay.Location = new System.Drawing.Point(133, 209);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(200, 22);
            this.dtpNgay.TabIndex = 10;
            // 
            // dgvDatSan
            // 
            this.dgvDatSan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatSan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatSan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDatSan,
            this.colTenNguoiDat,
            this.colLoaiSan,
            this.colSanSo,
            this.colGIoDa,
            this.colGioTra,
            this.colTien});
            this.dgvDatSan.Location = new System.Drawing.Point(470, 24);
            this.dgvDatSan.Name = "dgvDatSan";
            this.dgvDatSan.RowHeadersWidth = 51;
            this.dgvDatSan.RowTemplate.Height = 24;
            this.dgvDatSan.Size = new System.Drawing.Size(595, 437);
            this.dgvDatSan.TabIndex = 26;
            this.dgvDatSan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // colMaDatSan
            // 
            this.colMaDatSan.HeaderText = "Mã Đặt Sân";
            this.colMaDatSan.MinimumWidth = 6;
            this.colMaDatSan.Name = "colMaDatSan";
            // 
            // colTenNguoiDat
            // 
            this.colTenNguoiDat.HeaderText = "Tên Người Đặt";
            this.colTenNguoiDat.MinimumWidth = 6;
            this.colTenNguoiDat.Name = "colTenNguoiDat";
            // 
            // colLoaiSan
            // 
            this.colLoaiSan.HeaderText = "Loại Sân";
            this.colLoaiSan.MinimumWidth = 6;
            this.colLoaiSan.Name = "colLoaiSan";
            // 
            // colSanSo
            // 
            this.colSanSo.HeaderText = "Sân số";
            this.colSanSo.MinimumWidth = 6;
            this.colSanSo.Name = "colSanSo";
            // 
            // colGIoDa
            // 
            this.colGIoDa.HeaderText = "Giờ đá";
            this.colGIoDa.MinimumWidth = 6;
            this.colGIoDa.Name = "colGIoDa";
            // 
            // colGioTra
            // 
            this.colGioTra.HeaderText = "Giờ Trả";
            this.colGioTra.MinimumWidth = 6;
            this.colGioTra.Name = "colGioTra";
            // 
            // colTien
            // 
            this.colTien.HeaderText = "Tiền";
            this.colTien.MinimumWidth = 6;
            this.colTien.Name = "colTien";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 279);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 16);
            this.label1.TabIndex = 19;
            this.label1.Text = "Giờ trả";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(195, 279);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(28, 16);
            this.label9.TabIndex = 21;
            this.label9.Text = "Giờ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(317, 279);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(33, 16);
            this.label11.TabIndex = 20;
            this.label11.Text = "Phút";
            // 
            // cmbGioTra
            // 
            this.cmbGioTra.FormattingEnabled = true;
            this.cmbGioTra.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cmbGioTra.Location = new System.Drawing.Point(133, 271);
            this.cmbGioTra.Name = "cmbGioTra";
            this.cmbGioTra.Size = new System.Drawing.Size(56, 24);
            this.cmbGioTra.TabIndex = 23;
            // 
            // cmbPhutTra
            // 
            this.cmbPhutTra.FormattingEnabled = true;
            this.cmbPhutTra.Location = new System.Drawing.Point(229, 271);
            this.cmbPhutTra.Name = "cmbPhutTra";
            this.cmbPhutTra.Size = new System.Drawing.Size(73, 24);
            this.cmbPhutTra.TabIndex = 24;
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(245, 398);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(122, 60);
            this.btnXoa.TabIndex = 22;
            this.btnXoa.Text = "Xóa sân";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtTenNguoiDat);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.cmbLoaiSan);
            this.groupBox1.Controls.Add(this.cmbPhutTra);
            this.groupBox1.Controls.Add(this.cmbGioDa);
            this.groupBox1.Controls.Add(this.cmbSanSo);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmbPhutDa);
            this.groupBox1.Controls.Add(this.dtpNgay);
            this.groupBox1.Controls.Add(this.cmbGioTra);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 49);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(411, 316);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông Tin";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtTenNguoiDat
            // 
            this.txtTenNguoiDat.Location = new System.Drawing.Point(123, 40);
            this.txtTenNguoiDat.Name = "txtTenNguoiDat";
            this.txtTenNguoiDat.Size = new System.Drawing.Size(100, 22);
            this.txtTenNguoiDat.TabIndex = 25;
            this.txtTenNguoiDat.TextChanged += new System.EventHandler(this.txtTenNguoiDat_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 40);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Tên người đặt";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(499, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(595, 437);
            this.panel1.TabIndex = 28;
            // 
            // frmDatSan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1077, 508);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvDatSan);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnDatSua);
            this.Name = "frmDatSan";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.frmDatSan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatSan)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbPhutDa;
        private System.Windows.Forms.ComboBox cmbGioDa;
        private System.Windows.Forms.Button btnDatSua;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbSanSo;
        private System.Windows.Forms.ComboBox cmbLoaiSan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.DataGridView dgvDatSan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbGioTra;
        private System.Windows.Forms.ComboBox cmbPhutTra;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDatSan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNguoiDat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiSan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGIoDa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
        private System.Windows.Forms.TextBox txtTenNguoiDat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
    }
}