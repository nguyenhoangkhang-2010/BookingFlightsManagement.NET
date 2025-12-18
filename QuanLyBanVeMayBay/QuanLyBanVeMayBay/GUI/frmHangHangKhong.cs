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
    public partial class frmHangHangKhong : Form
    {
        public frmHangHangKhong()
        {
            InitializeComponent();
            LoadDuLieu();
            this.btnThem.Click += BtnThem_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnReset.Click += BtnReset_Click;
            this.dtgvHHK.CellClick += DtgvHHK_CellClick;
        }

        private void DtgvHHK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaHang.Text = dtgvHHK.Rows[e.RowIndex].Cells["MAHANG"].Value.ToString();
                txtTenHang.Text = dtgvHHK.Rows[e.RowIndex].Cells["TENHANG"].Value?.ToString();
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtMaHang.Clear();
            txtTenHang.Clear();
            LoadDuLieu();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaHang.Text.Trim();
            string ten = txtTenHang.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn mã hãng để sửa.");
                return;
            }

            if (DALHangHangKhong.Instance.SuaHang(ma, ten))
            {
                MessageBox.Show("Sửa thành công.");
                LoadDuLieu();
            }
            else
            {
                MessageBox.Show("Sửa thất bại.");
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaHang.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn mã hãng để xóa.");
                return;
            }

            if (DALHangHangKhong.Instance.XoaHang(ma))
            {
                MessageBox.Show("Xóa thành công.");
                LoadDuLieu();
            }
            else
            {
                MessageBox.Show("Xóa thất bại.");
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaHang.Text.Trim();
            string ten = txtTenHang.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng nhập mã hãng.");
                return;
            }

            if (DALHangHangKhong.Instance.ThemHang(ma, ten))
            {
                MessageBox.Show("Thêm thành công.");
                LoadDuLieu();
            }
            else
            {
                MessageBox.Show("Thêm thất bại hoặc mã hãng đã tồn tại.");
            }
        }

        private void LoadDuLieu()
        {
            dtgvHHK.DataSource = DALHangHangKhong.Instance.LoadHangHangKhong();
            dtgvHHK.ClearSelection();
        }
    }
}
