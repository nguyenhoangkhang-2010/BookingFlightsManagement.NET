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
    public partial class frmQuanLySanBay : Form
    {
        public frmQuanLySanBay()
        {
            InitializeComponent();
            this.Load += FrmQuanLySanBay_Load;
            this.dgvSanBay.CellClick += DgvSanBay_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnLamMoi.Click += BtnLamMoi_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnXoa.Click += BtnXoa_Click;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (SanBayDAL.Instance.SuaSanBay(txtMa.Text, txtTen.Text, txtTP.Text, txtNuoc.Text))
            {
                MessageBox.Show("Sửa thành công!");
                LoadData();
            }
            else MessageBox.Show("Sửa thất bại!");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (SanBayDAL.Instance.XoaSanBay(txtMa.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    BtnLamMoi_Click(sender, e);
                }
                else MessageBox.Show("Không thể xóa (Sân bay này đang có chuyến bay hoạt động)!");
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtTP.Text = "";
            txtNuoc.Text = "";
            txtMa.Enabled = true;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (SanBayDAL.Instance.ThemSanBay(txtMa.Text, txtTen.Text, txtTP.Text, txtNuoc.Text))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                BtnLamMoi_Click(sender, e);
            }
            else MessageBox.Show("Thêm thất bại (Trùng mã?)");
        }

        private void DgvSanBay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanBay.Rows[e.RowIndex];
                txtMa.Text = row.Cells["MASANBAY"].Value.ToString();
                txtTen.Text = row.Cells["TENSANBAY"].Value.ToString();
                txtTP.Text = row.Cells["THANHPHO"].Value.ToString();
                txtNuoc.Text = row.Cells["DATNUOC"].Value.ToString();

                txtMa.Enabled = false;
            }
        }

        private void FrmQuanLySanBay_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            dgvSanBay.DataSource = SanBayDAL.Instance.GetListSanBay();
        }
    }
}
