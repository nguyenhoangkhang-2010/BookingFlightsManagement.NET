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
    public partial class frmHangVe : Form
    {
        public frmHangVe()
        {
            InitializeComponent();
            LoadHangVe();
            this.dtgvHangVe.CellClick += DtgvHangVe_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnReset.Click += BtnReset_Click;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (HangVeDAL.Instance.UpdateHangVe(txtMaHangVe.Text, txtTenHangVe.Text,
                int.Parse(txtSoLuong.Text), decimal.Parse(txtGiaTien.Text)))
            {
                MessageBox.Show("Sửa thành công!");
                LoadHangVe();
            }
            else
                MessageBox.Show("Sửa thất bại!");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (HangVeDAL.Instance.DeleteHangVe(txtMaHangVe.Text))
            {
                MessageBox.Show("Xóa thành công!");
                LoadHangVe();
                ResetForm();
            }
            else
                MessageBox.Show("Xóa thất bại!");
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (HangVeDAL.Instance.InsertHangVe(txtMaHangVe.Text, txtTenHangVe.Text,
                int.Parse(txtSoLuong.Text), decimal.Parse(txtGiaTien.Text)))
            {
                MessageBox.Show("Thêm thành công!");
                LoadHangVe();
            }
            else
                MessageBox.Show("Thêm thất bại!");
        }

        private void DtgvHangVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgvHangVe.Rows[e.RowIndex];
                txtMaHangVe.Text = row.Cells["MAHANGVE"].Value.ToString();
                txtTenHangVe.Text = row.Cells["TENHANGVE"].Value.ToString();
                txtSoLuong.Text = row.Cells["SOLUONG"].Value.ToString();
                txtGiaTien.Text = row.Cells["GIATIEN"].Value.ToString();
            }
        }
        private void ResetForm()
        {
            txtMaHangVe.Clear();
            txtTenHangVe.Clear();
            txtSoLuong.Clear();
            txtGiaTien.Clear();
        }
        private void LoadHangVe()
        {
            dtgvHangVe.DataSource = HangVeDAL.Instance.LoadHangVe();
        }
    }
}
