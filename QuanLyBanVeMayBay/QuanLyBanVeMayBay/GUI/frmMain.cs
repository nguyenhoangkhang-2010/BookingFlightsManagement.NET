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
    public partial class frmMain: Form
    {
        private Account loginAccount;
        private Form currentFormChild;

        public frmMain(Account acc)
        {
            InitializeComponent();
            this.loginAccount = acc;
            this.btnTrangChu.Click += BtnTrangChu_Click;
            this.btnThongTin.Click += BtnThongTin_Click;
            this.btnVeCuaToi.Click += BtnVeCuaToi_Click;
            this.btnDangXuat.Click += BtnDangXuat_Click;
            this.btnQuanLi.Click += BtnQuanLi_Click;
            this.btnHome.Click += BtnHome_Click;
            this.btnBackToHom.Click += BtnBackToHom_Click;
            this.btnDangXuatAdmin.Click += BtnDangXuat_Click;
            this.btnQLCB.Click += BtnQLCB_Click;
            this.btnQLTB.Click += BtnQLTB_Click;
            this.btnQLHB.Click += BtnQLHB_Click;
            this.btnQLHV.Click += BtnQLHV_Click;
            this.btnQLLV.Click += BtnQLLV_Click;
            this.btnQLDT.Click += BtnQLDT_Click;
            this.btnQLDH.Click += BtnQLDH_Click;
            this.btnQLSB.Click += BtnQLSB_Click;
            this.btnQLKH.Click += BtnQLKH_Click;
            this.btnQLKM.Click += BtnQLKM_Click;
            this.btnQLTK.Click += BtnQLTK_Click;
            pnlMenuAdmin.Visible = false;
            pnlMenuUser.Visible = true;

            this.Load += FrmMain_Load;
            PhanQuyen();
        }

        private void BtnQLTK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyTaiKhoan());
        }

        private void BtnQLKM_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyKhuyenMai());
        }

        private void BtnQLKH_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyKhachHang());
        }

        private void BtnQLSB_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLySanBay());
        }

        private void BtnQLDH_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDonHang());
        }

        private void BtnQLDT_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDoanhThu());
        }

        private void BtnQLLV_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLoaiVe());
        }

        private void BtnQLHV_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHangVe());
        }

        private void BtnQLHB_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHangHangKhong());
        }

        private void BtnQLTB_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTuyenBay());
        }

        private void BtnQLCB_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyChuyenBay());
        }

        private void BtnBackToHom_Click(object sender, EventArgs e)
        {
            pnlMenuAdmin.Visible = false;

            pnlMenuUser.Visible = true;   
            pnlMenuUser.Dock = DockStyle.Left;

            OpenChildForm(new frmHome());
        }

        private void BtnQuanLi_Click(object sender, EventArgs e)
        {
            if (loginAccount.VaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
                return;
            }

            pnlMenuUser.Visible = false;  

            pnlMenuAdmin.Visible = true; 
            pnlMenuAdmin.Dock = DockStyle.Left;

            //Mở mặc định trang đầu tiên của Admin, chua tao form nen m tu sua lai cai nay neu muon hien trang nao dau
             OpenChildForm(new frmQuanLyChuyenBay());
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHome());
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmHome());

        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?","Xác nhận",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question
             );

            if (result == DialogResult.Yes)
            {
                this.loginAccount = null;    
                this.Close();
            }
        }

        private void BtnVeCuaToi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLichSuDatVe(loginAccount.MaTK));
        }

        private void BtnThongTin_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongTinCaNhan(loginAccount));
        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBanVe(loginAccount.MaTK));
        }

        void PhanQuyen()
        {
            if (loginAccount.VaiTro == "Admin")
            {
                btnQuanLi.Visible = true;
            }
            else
            {
                btnQuanLi.Visible = false;
                btnVeCuaToi.Visible = true;
            }
        }
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null) currentFormChild.Close();
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlBody.Controls.Add(childForm);
            pnlBody.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
    }
}
