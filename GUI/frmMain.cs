using ShopAoSoMi.BLL;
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
    public partial class frmMain : Form
    {
        AoSoMiBLL bll = new AoSoMiBLL();
        public frmMain() { 
        InitializeComponent(); 


        LoadData(); 
        }



        void LoadData() { dgvSP.DataSource = bll.LayDS(); }
        void Reset() { txtMa.Clear(); txtTen.Clear(); txtHieu.Clear(); txtSize.Clear(); txtGia.Clear(); txtSL.Clear(); }

        AoSoMi GetInfo()
        {
            return new AoSoMi(
                string.IsNullOrEmpty(txtMa.Text) ? 0 : int.Parse(txtMa.Text),
                txtTen.Text, txtHieu.Text, txtSize.Text,
                decimal.Parse(txtGia.Text), int.Parse(txtSL.Text)
            );
        }

        private void dgvSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var r = dgvSP.Rows[e.RowIndex];
                txtMa.Text = r.Cells["MaSP"].Value.ToString();
                txtTen.Text = r.Cells["TenSP"].Value.ToString();
                txtHieu.Text = r.Cells["ThuongHieu"].Value.ToString();
                txtSize.Text = r.Cells["Size"].Value.ToString();
                txtGia.Text = decimal.Parse(r.Cells["GiaBan"].Value.ToString()).ToString("0");
                txtSL.Text = r.Cells["SoLuong"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try { MessageBox.Show(bll.Them(GetInfo())); LoadData(); Reset(); } catch { MessageBox.Show("Lỗi nhập liệu"); }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            try { MessageBox.Show(bll.Sua(GetInfo())); LoadData(); Reset(); } catch { MessageBox.Show("Lỗi nhập liệu"); }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtMa.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa trong danh sách trước!", "Chưa chọn hàng");
                return; 
            }

            
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int maSP = int.Parse(txtMa.Text);
                    MessageBox.Show(bll.Xoa(maSP));
                    LoadData(); 
                    Reset();    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
                }
            }
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvSP.DataSource = bll.TimKiem(txtTim.Text);
        }
        private void btnBanHang_Click(object sender, EventArgs e)
        {
            this.Hide(); new frmBanHang().ShowDialog(); this.Show();
        }
    }
}
