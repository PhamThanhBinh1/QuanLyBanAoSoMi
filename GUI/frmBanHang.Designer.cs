namespace ShopAoSoMi.GUI
{
    partial class frmBanHang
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
            cbSP = new ComboBox();
            numSL = new NumericUpDown();
            btnThemGio = new Button();
            btnThanhToan = new Button();
            lblTong = new Label();
            dgvGio = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numSL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGio).BeginInit();
            SuspendLayout();
            // 
            // cbSP
            // 
            cbSP.FormattingEnabled = true;
            cbSP.Location = new Point(78, 67);
            cbSP.Name = "cbSP";
            cbSP.Size = new Size(137, 23);
            cbSP.TabIndex = 0;
            // 
            // numSL
            // 
            numSL.Location = new Point(78, 123);
            numSL.Name = "numSL";
            numSL.Size = new Size(137, 23);
            numSL.TabIndex = 1;
            // 
            // btnThemGio
            // 
            btnThemGio.Location = new Point(69, 171);
            btnThemGio.Name = "btnThemGio";
            btnThemGio.Size = new Size(137, 23);
            btnThemGio.TabIndex = 2;
            btnThemGio.Text = "Thêm";
            btnThemGio.UseVisualStyleBackColor = true;
            btnThemGio.Click += btnThemGio_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(110, 263);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(96, 23);
            btnThanhToan.TabIndex = 3;
            btnThanhToan.Text = "Thanh Toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Location = new Point(29, 229);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(61, 15);
            lblTong.TabIndex = 4;
            lblTong.Text = "Tổng Tiền";
            // 
            // dgvGio
            // 
            dgvGio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGio.Location = new Point(465, 50);
            dgvGio.Name = "dgvGio";
            dgvGio.Size = new Size(276, 336);
            dgvGio.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 75);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 6;
            label1.Text = "Sản Phẩm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 131);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 7;
            label2.Text = "Số Lượng";
            // 
            // frmBanHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvGio);
            Controls.Add(lblTong);
            Controls.Add(btnThanhToan);
            Controls.Add(btnThemGio);
            Controls.Add(numSL);
            Controls.Add(cbSP);
            Name = "frmBanHang";
            Text = "frmBanHang";
            ((System.ComponentModel.ISupportInitialize)numSL).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbSP;
        private NumericUpDown numSL;
        private Button btnThemGio;
        private Button btnThanhToan;
        private Label lblTong;
        private DataGridView dgvGio;
        private Label label1;
        private Label label2;
    }
}