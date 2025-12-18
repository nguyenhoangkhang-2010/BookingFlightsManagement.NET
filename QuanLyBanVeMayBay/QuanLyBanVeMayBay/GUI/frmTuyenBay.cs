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
    public partial class frmTuyenBay : Form
    {
        public frmTuyenBay()
        {
            InitializeComponent();
            LoadDanhSachTuyenBay();
            this.dtgvTuyenBay.CellClick += DtgvTuyenBay_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnReset.Click += BtnReset_Click;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtMaTuyenBay.Clear();
            txtSanBayDen.Clear();
            txtSanBayDi.Clear();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (TuyenBayDAL.Instance.XoaTuyenBay(txtMaTuyenBay.Text))
            {
                MessageBox.Show("Xóa thành công!");
                LoadDanhSachTuyenBay();
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (TuyenBayDAL.Instance.SuaTuyenBay(txtMaTuyenBay.Text, txtSanBayDi.Text, txtSanBayDen.Text))
            {
                MessageBox.Show("Sửa thành công!");
                LoadDanhSachTuyenBay();
            }
            else
            {
                MessageBox.Show("Sửa thất bại!");
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (TuyenBayDAL.Instance.ThemTuyenBay(txtMaTuyenBay.Text, txtSanBayDi.Text, txtSanBayDen.Text))
            {
                MessageBox.Show("Thêm thành công!");
                LoadDanhSachTuyenBay();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void DtgvTuyenBay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgvTuyenBay.Rows[e.RowIndex];
                txtMaTuyenBay.Text = row.Cells["MATUYENBAY"].Value.ToString().Trim();
                txtSanBayDi.Text = row.Cells["MASANBAYDI"].Value.ToString().Trim();
                txtSanBayDen.Text = row.Cells["MASANBAYDEN"].Value.ToString().Trim();
            }
        }

        private void LoadDanhSachTuyenBay()
        {
            dtgvTuyenBay.DataSource = TuyenBayDAL.Instance.LoadDanhSachTuyenBay();
        }

    }
}
