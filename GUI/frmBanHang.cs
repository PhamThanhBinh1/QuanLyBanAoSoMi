using ShopAoSoMi.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShopAoSoMi.GUI
{
    public partial class frmBanHang : Form
    {
        List<GioHangItem> gio = new List<GioHangItem>();
        public frmBanHang()
        {
            InitializeComponent();
            cbSP.DataSource = new BLL.AoSoMiBLL().LayDS();
            cbSP.DisplayMember = "TenSP"; cbSP.ValueMember = "MaSP";
        }

        private void btnThemGio_Click(object sender, EventArgs e)
        {
            System.Data.DataRowView row = (System.Data.DataRowView)cbSP.SelectedItem;
            gio.Add(new GioHangItem
            {
                MaSP = (int)row["MaSP"],
                TenSP = row["TenSP"].ToString(),
                DonGia = decimal.Parse(row["GiaBan"].ToString()),
                SoLuong = (int)numSL.Value
            });
            dgvGio.DataSource = null; dgvGio.DataSource = gio;
            lblTong.Text = gio.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã thanh toán: " + lblTong.Text);
            gio.Clear(); dgvGio.DataSource = null; lblTong.Text = "0 VNĐ";
        }
    }
}
