using QuanLyBanVeMayBay.DAL;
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
    public partial class frmQuanLyTaiKhoan : Form
    {
        public frmQuanLyTaiKhoan()
        {
            InitializeComponent();
            this.Load += FrmQuanLyTaiKhoan_Load;
            this.dtgvTaiKhoan.CellClick += DtgvTaiKhoan_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnReset.Click += BtnReset_Click;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ResetControls();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string maTK = txtMaTaiKhoan.Text.Trim();
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string vaiTro = cboVaiTro.Text;

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(vaiTro))
            {
                MessageBox.Show("Vui lòng không để trống thông tin!", "Cảnh báo");
                return;
            }

            if (TaiKhoanDAL.Instance.SuaTaiKhoan(maTK, tenDN, matKhau, vaiTro))
            {
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo");
                LoadListTaiKhoan();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi");
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string maTK = txtMaTaiKhoan.Text;

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản [{maTK}]?\nLưu ý: Nếu tài khoản đã dùng để đặt vé hoặc quản lý, bạn không thể xóa.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (TaiKhoanDAL.Instance.XoaTaiKhoan(maTK))
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo");
                        LoadListTaiKhoan();
                        ResetControls();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại! Có thể mã không tồn tại.", "Lỗi");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: Không thể xóa tài khoản này vì dữ liệu đang được sử dụng ở bảng khác.\n" + ex.Message, "Lỗi hệ thống");
                }
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string maTK = txtMaTaiKhoan.Text.Trim();
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string vaiTro = cboVaiTro.Text;

            if (string.IsNullOrEmpty(maTK) || string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(vaiTro))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin: Mã, Tên ĐN, Mật khẩu, Vai trò.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TaiKhoanDAL.Instance.CheckExistMaTK(maTK))
            {
                MessageBox.Show("Mã tài khoản này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (TaiKhoanDAL.Instance.CheckExistTenDN(tenDN))
            {
                MessageBox.Show("Tên đăng nhập đã có người sử dụng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (TaiKhoanDAL.Instance.ThemTaiKhoan(maTK, tenDN, matKhau, vaiTro))
            {
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo");
                LoadListTaiKhoan();
                ResetControls();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!", "Lỗi");
            }
        }

        private void DtgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgvTaiKhoan.Rows[e.RowIndex];

                txtMaTaiKhoan.Text = row.Cells["MaTK"].Value.ToString();
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                cboVaiTro.Text = row.Cells["VaiTro"].Value.ToString();

                txtMaTaiKhoan.ReadOnly = true; 
                btnThem.Enabled = false; 
                btnSua.Enabled = true;   
                btnXoa.Enabled = true;  
            }
        }

        private void FrmQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            if(cboVaiTro.Items.Count == 0)
            {
                cboVaiTro.Items.Add("Admin");
                cboVaiTro.Items.Add("User");
            }

            LoadListTaiKhoan();
            ResetControls();
        }
        void LoadListTaiKhoan()
        {
            dtgvTaiKhoan.DataSource = TaiKhoanDAL.Instance.GetListTaiKhoan();

            if (dtgvTaiKhoan.Columns.Count > 0)
            {
                dtgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã Tài Khoản";
                dtgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên Đăng Nhập";
                dtgvTaiKhoan.Columns["MatKhau"].HeaderText = "Mật Khẩu";
                dtgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai Trò";

                if (dtgvTaiKhoan.Columns.Contains("NgayTao"))
                {
                    dtgvTaiKhoan.Columns["NgayTao"].HeaderText = "Ngày Tạo";
                    dtgvTaiKhoan.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    dtgvTaiKhoan.Columns["NgayTao"].Width = 150;
                }
            }
        }
        void ResetControls()
        {
            txtMaTaiKhoan.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            cboVaiTro.SelectedIndex = -1;

            txtMaTaiKhoan.ReadOnly = false;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
    }
}
