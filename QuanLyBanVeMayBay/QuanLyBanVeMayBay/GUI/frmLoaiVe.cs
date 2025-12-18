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
    public partial class frmLoaiVe : Form
    {
        public frmLoaiVe()
        {
            InitializeComponent();
            LoadLoaiVe();
            this.dtgvLoaiVe.CellClick += DtgvLoaiVe_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnReset.Click += BtnReset_Click;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ClearTextBox();
            LoadLoaiVe();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (txtMaLoaiVe.Text == "")
            {
                MessageBox.Show("Vui lòng chọn loại vé để sửa!");
                return;
            }

            bool result = LoaiVeDAL.Instance.UpdateLoaiVe(
                txtMaLoaiVe.Text,
                txtTenLoaiVe.Text,
                decimal.Parse(txtGiaTien.Text)
            );

            if (result)
            {
                MessageBox.Show("Sửa thành công!");
                LoadLoaiVe();
            }
            else
            {
                MessageBox.Show("Sửa thất bại!");
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaLoaiVe.Text == "")
            {
                MessageBox.Show("Vui lòng chọn loại vé để xóa!");
                return;
            }

            bool result = LoaiVeDAL.Instance.DeleteLoaiVe(txtMaLoaiVe.Text);
            if (result)
            {
                MessageBox.Show("Xóa thành công!");
                LoadLoaiVe();
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaLoaiVe.Text == "" || txtTenLoaiVe.Text == "" || txtGiaTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            bool result = LoaiVeDAL.Instance.InsertLoaiVe(
                txtMaLoaiVe.Text,
                txtTenLoaiVe.Text,
                decimal.Parse(txtGiaTien.Text)
            );

            if (result)
            {
                MessageBox.Show("Thêm thành công!");
                LoadLoaiVe();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void DtgvLoaiVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgvLoaiVe.Rows[e.RowIndex];
                txtMaLoaiVe.Text = row.Cells["MALOAIVE"].Value.ToString();
                txtTenLoaiVe.Text = row.Cells["TELOAIVE"].Value.ToString();
                txtGiaTien.Text = row.Cells["GIATIEN"].Value.ToString();
            }
        }

        private void LoadLoaiVe()
        {
            dtgvLoaiVe.DataSource = LoaiVeDAL.Instance.LoadLoaiVe();
            ClearTextBox();
        }
        private void ClearTextBox()
        {
            txtMaLoaiVe.Clear();
            txtTenLoaiVe.Clear();
            txtGiaTien.Clear();
        }
    }
}
