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
    public partial class frmQuanLyKhachHang : Form
    {
        public frmQuanLyKhachHang()
        {
            InitializeComponent();
            this.Load += FrmQuanLyKhachHang_Load;
            this.btnTim.Click += BtnTim_Click;
            this.btnLamMoi.Click += BtnLamMoi_Click;
            this.dgvKhachHang.CellClick += DgvKhachHang_CellClick;
        }

        private void DgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

                txtHoTen.Text = row.Cells["HOTEN"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value.ToString();
                txtDiaChi.Text = row.Cells["DIACHI"].Value.ToString();

                if (row.Cells["TenDangNhap"].Value != DBNull.Value)
                    txtUser.Text = row.Cells["TenDangNhap"].Value.ToString();
                else
                    txtUser.Text = "Chưa có TK";
            }
        }

        void ClearTextBoxes()
        {
            txtHoTen.Text = ""; txtSDT.Text = ""; txtCCCD.Text = "";
            txtDiaChi.Text = ""; txtUser.Text = "";
        }
        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            LoadData();
            ClearTextBoxes();
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
            }
            else
            {
                dgvKhachHang.DataSource = KhachHangDAL.Instance.TimKiemKhachHang(keyword);
            }
        }

        private void FrmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            CustomizeGrid();
        }
        void LoadData()
        {
            dgvKhachHang.DataSource = KhachHangDAL.Instance.GetDanhSachKhachHang();
        }
        void CustomizeGrid()
        {
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.ReadOnly = true;

            // Đặt tên cột tiếng Việt
            if (dgvKhachHang.Columns["MAKH"] != null) dgvKhachHang.Columns["MAKH"].HeaderText = "Mã KH";
            if (dgvKhachHang.Columns["HOTEN"] != null) dgvKhachHang.Columns["HOTEN"].HeaderText = "Họ Tên";
            if (dgvKhachHang.Columns["SDT"] != null) dgvKhachHang.Columns["SDT"].HeaderText = "SĐT";
            if (dgvKhachHang.Columns["CCCD"] != null) dgvKhachHang.Columns["CCCD"].HeaderText = "CCCD/CMND";
            if (dgvKhachHang.Columns["GIOITINH"] != null) dgvKhachHang.Columns["GIOITINH"].HeaderText = "Giới Tính";
            if (dgvKhachHang.Columns["TenDangNhap"] != null) dgvKhachHang.Columns["TenDangNhap"].HeaderText = "Tài Khoản";

            // if (dgvKhachHang.Columns["DIACHI"] != null) dgvKhachHang.Columns["DIACHI"].Visible = false;
        }
    }
}
