using QuanLyBanVeMayBay.DAL;
using QuanLyBanVeMayBay.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanVeMayBay.GUI
{
    public partial class frmLogin: Form
    {
        public frmLogin()
        {
            InitializeComponent();
            this.btnExit.Click += BtnExit_Click;
            this.btnLogin.Click += BtnLogin_Click;
            this.txtPass.PasswordChar = '*';
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            if (AccountDAL.Instance.Login(user, pass))
            {
                Account loginAccount = AccountDAL.Instance.GetAccountByUserName(user);

                frmMain f = new frmMain(loginAccount);
                this.Hide();
                f.ShowDialog();

                this.Show();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
