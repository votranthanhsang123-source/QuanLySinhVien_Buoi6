namespace QuanLySinhVien.UI;
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        txtHoTen = new TextBox();
        txtDiem = new TextBox();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnTaiLai = new Button();
        btnLocDat = new Button();
        dgvSinhVien = new DataGridView();
        lblTrangThai = new Label();
        label4 = new Label();
        cboLop = new ComboBox();
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        label1.Location = new Point(126, 9);
        label1.Name = "label1";
        label1.Size = new Size(677, 47);
        label1.TabIndex = 0;
        label1.Text = "QUẢN LÍ SINH VIÊN - EF CORE (CRUD ĐẦY ĐỦ) ";
        // 
        // label2
        // 
        label2.Font = new Font("Segoe UI", 12F);
        label2.Location = new Point(34, 87);
        label2.Name = "label2";
        label2.Size = new Size(79, 42);
        label2.TabIndex = 1;
        label2.Text = "Họ tên:";
        // 
        // label3
        // 
        label3.Font = new Font("Segoe UI", 12F);
        label3.Location = new Point(548, 87);
        label3.Name = "label3";
        label3.Size = new Size(60, 47);
        label3.TabIndex = 2;
        label3.Text = "Điểm:";
        // 
        // txtHoTen
        // 
        txtHoTen.Location = new Point(119, 87);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(344, 27);
        txtHoTen.TabIndex = 3;
        // 
        // txtDiem
        // 
        txtDiem.Location = new Point(614, 87);
        txtDiem.Name = "txtDiem";
        txtDiem.Size = new Size(134, 27);
        txtDiem.TabIndex = 4;
        // 
        // btnThem
        // 
        btnThem.Location = new Point(34, 173);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(117, 29);
        btnThem.TabIndex = 5;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = true;
        btnThem.Click += btnThem_Click;
        // 
        // btnSua
        // 
        btnSua.Location = new Point(180, 173);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(123, 29);
        btnSua.TabIndex = 6;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = true;
        btnSua.Click += btnSua_Click;
        // 
        // btnXoa
        // 
        btnXoa.Location = new Point(326, 173);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(127, 29);
        btnXoa.TabIndex = 7;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnTaiLai
        // 
        btnTaiLai.Location = new Point(483, 173);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Size = new Size(160, 28);
        btnTaiLai.TabIndex = 8;
        btnTaiLai.Text = "Tải lại danh sách";
        btnTaiLai.UseVisualStyleBackColor = true;
        btnTaiLai.Click += btnTaiLai_Click;
        // 
        // btnLocDat
        // 
        btnLocDat.Location = new Point(668, 173);
        btnLocDat.Name = "btnLocDat";
        btnLocDat.Size = new Size(202, 29);
        btnLocDat.TabIndex = 9;
        btnLocDat.Text = "Lọc SV đạt (LINQ)";
        btnLocDat.UseVisualStyleBackColor = true;
        btnLocDat.Click += btnLocDat_Click;
        // 
        // dgvSinhVien
        // 
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSinhVien.Location = new Point(34, 224);
        dgvSinhVien.Name = "dgvSinhVien";
        dgvSinhVien.RowHeadersWidth = 51;
        dgvSinhVien.Size = new Size(836, 263);
        dgvSinhVien.TabIndex = 10;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Location = new Point(34, 510);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(836, 50);
        lblTrangThai.TabIndex = 14;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Segoe UI", 12F);
        label4.Location = new Point(548, 134);
        label4.Name = "label4";
        label4.Size = new Size(55, 28);
        label4.TabIndex = 12;
        label4.Text = "Class";
        // 
        // cboLop
        // 
        cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLop.FormattingEnabled = true;
        cboLop.Location = new Point(614, 134);
        cboLop.Name = "cboLop";
        cboLop.Size = new Size(211, 28);
        cboLop.TabIndex = 13;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(891, 569);
        Controls.Add(cboLop);
        Controls.Add(label4);
        Controls.Add(lblTrangThai);
        Controls.Add(dgvSinhVien);
        Controls.Add(btnLocDat);
        Controls.Add(btnTaiLai);
        Controls.Add(btnXoa);
        Controls.Add(btnSua);
        Controls.Add(btnThem);
        Controls.Add(txtDiem);
        Controls.Add(txtHoTen);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Name = "Form1";
        Text = "Quản lí sinh viên - EF Core CRUD";
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private Button button1;
        private Button button2;
        private Button btnXoa;
        private Button btnTaiLai;
        private Button btnLocDat;
        private Button btnSua;
        private DataGridView dgvSinhVien;
        private Button btnThem;
        private Label lblTrangThai;
        private Label label4;
        private ComboBox cboLop;
    }

