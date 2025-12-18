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
using QuanLyBanVeMayBay.DAL;

namespace QuanLyBanVeMayBay.GUI
{
    public partial class frmThongTinCaNhan: Form
    {
        private string maTaiKhoan;
        private Account taiKhoanHienTai;
        public frmThongTinCaNhan(Account acc)
        {
            InitializeComponent();
            this.taiKhoanHienTai = acc;
            this.maTaiKhoan = acc.MaTK;
            this.Load += FrmThongTinCaNhan_Load;
            this.btnLuu.Click += BtnLuu_Click;

        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên và Số điện thoại!");
                return;
            }

            if (txtSDT.Text.Length < 10)
            {
                MessageBox.Show("Số điện thoại không hợp lệ!"); return;
            }

            string ten = txtHoTen.Text;
            string sdt = txtSDT.Text;
            string cccd = txtCCCD.Text;
            string diachi = txtDiaChi.Text;
            DateTime ngaysinh = dtpNgaySinh.Value;
            string gt = cboGioiTinh.Text;

            bool ketQua = KhachHangDAL.Instance.LuuThongTin(maTaiKhoan, ten, sdt, cccd, diachi, ngaysinh, gt);

            if (ketQua)
            {
                MessageBox.Show("Cập nhật hồ sơ thành công!");
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi lưu!");
            }
        }

        void LoadData()
        {
            txtTenDangNhap.Text = taiKhoanHienTai.TenDangNhap;
            txtVaiTro.Text = taiKhoanHienTai.VaiTro;

            KhachHang kh = KhachHangDAL.Instance.GetKhachHangByMaTK(maTaiKhoan);

            if (kh != null)
            {
                txtHoTen.Text = kh.TenKH;
                txtSDT.Text = kh.SDT;
                txtCCCD.Text = kh.CCCD;
                txtDiaChi.Text = kh.DiaChi;
                dtpNgaySinh.Value = kh.NgaySinh;
                cboGioiTinh.Text = kh.GioiTinh;
            }
            else
            {
                cboGioiTinh.SelectedIndex = 0;
            }
        }
        private void FrmThongTinCaNhan_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
