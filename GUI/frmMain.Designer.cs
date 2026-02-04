namespace ShopAoSoMi.GUI
{
    partial class frmMain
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
            txtMa = new TextBox();
            txtTen = new TextBox();
            txtHieu = new TextBox();
            txtSize = new TextBox();
            txtGia = new TextBox();
            txtSL = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTim = new Button();
            btnBanHang = new Button();
            dgvSP = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtTim = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSP).BeginInit();
            SuspendLayout();
            // 
            // txtMa
            // 
            txtMa.Location = new Point(79, 108);
            txtMa.Name = "txtMa";
            txtMa.Size = new Size(100, 23);
            txtMa.TabIndex = 0;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(207, 108);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(100, 23);
            txtTen.TabIndex = 1;
            // 
            // txtHieu
            // 
            txtHieu.Location = new Point(207, 182);
            txtHieu.Name = "txtHieu";
            txtHieu.Size = new Size(100, 23);
            txtHieu.TabIndex = 2;
            // 
            // txtSize
            // 
            txtSize.Location = new Point(346, 108);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(100, 23);
            txtSize.TabIndex = 3;
            // 
            // txtGia
            // 
            txtGia.Location = new Point(346, 182);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(100, 23);
            txtGia.TabIndex = 4;
            // 
            // txtSL
            // 
            txtSL.Location = new Point(79, 182);
            txtSL.Name = "txtSL";
            txtSL.Size = new Size(100, 23);
            txtSL.TabIndex = 5;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(585, 75);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.TextChanged += btnThem_Click;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(585, 118);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.TextChanged += btnSua_Click;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(585, 161);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.TextChanged += btnXoa_Click;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(713, 22);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(75, 23);
            btnTim.TabIndex = 10;
            btnTim.Text = "Tìm Kiếm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.TextChanged += btnTim_Click;
            btnTim.Click += btnTim_Click;
            // 
            // btnBanHang
            // 
            btnBanHang.Location = new Point(585, 203);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Size = new Size(75, 23);
            btnBanHang.TabIndex = 11;
            btnBanHang.Text = "Bán Hàng";
            btnBanHang.UseVisualStyleBackColor = true;
            btnBanHang.TextChanged += btnBanHang_Click;
            btnBanHang.Click += btnBanHang_Click;
            // 
            // dgvSP
            // 
            dgvSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSP.Location = new Point(67, 251);
            dgvSP.Name = "dgvSP";
            dgvSP.Size = new Size(670, 187);
            dgvSP.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 90);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 13;
            label1.Text = "Mã SP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(207, 90);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 14;
            label2.Text = "Tên SP";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(207, 161);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 15;
            label3.Text = "Thương Hiệu";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(346, 90);
            label4.Name = "label4";
            label4.Size = new Size(27, 15);
            label4.TabIndex = 16;
            label4.Text = "Size";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(346, 161);
            label5.Name = "label5";
            label5.Size = new Size(24, 15);
            label5.TabIndex = 17;
            label5.Text = "Giá";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(79, 161);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 18;
            label6.Text = "Số Lượng";
            // 
            // txtTim
            // 
            txtTim.Location = new Point(585, 22);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(122, 23);
            txtTim.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(279, 18);
            label7.Name = "label7";
            label7.Size = new Size(205, 31);
            label7.TabIndex = 20;
            label7.Text = "Phiếu Bán Hàng";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(txtTim);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvSP);
            Controls.Add(btnBanHang);
            Controls.Add(btnTim);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtSL);
            Controls.Add(txtGia);
            Controls.Add(txtSize);
            Controls.Add(txtHieu);
            Controls.Add(txtTen);
            Controls.Add(txtMa);
            Name = "frmMain";
            Text = "frmMain";
            ((System.ComponentModel.ISupportInitialize)dgvSP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMa;
        private TextBox txtTen;
        private TextBox txtHieu;
        private TextBox txtSize;
        private TextBox txtGia;
        private TextBox txtSL;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTim;
        private Button btnBanHang;
        private DataGridView dgvSP;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtTim;
        private Label label7;
    }
}