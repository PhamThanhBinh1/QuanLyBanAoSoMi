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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap() { InitializeComponent();  }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (new BLL.TaiKhoanBLL().Login(txtUser.Text, txtPass.Text))
            {
                MessageBox.Show("Đăng nhập thành công!");
                this.Hide();
                new frmMain().ShowDialog();
                this.Close();
            }
            else MessageBox.Show("Sai thông tin!");
        }

        private void chkHienThi_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienThi.Checked)
            {
               
                txtPass.UseSystemPasswordChar = false;
                
                txtPass.PasswordChar = '\0';
            }
            else
            {
               
                txtPass.UseSystemPasswordChar = true;
            }
        }
    }
}


