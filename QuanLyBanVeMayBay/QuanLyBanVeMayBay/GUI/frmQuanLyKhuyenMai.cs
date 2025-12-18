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
    public partial class frmQuanLyKhuyenMai : Form
    {
        public frmQuanLyKhuyenMai()
        {
            InitializeComponent();
            this.Load += FrmQuanLyKhuyenMai_Load;
            this.dtgvKhuyenMai.CellClick += DtgvKhuyenMai_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnReset.Click += BtnReset_Click;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtID.Text = "";
            txtMoTa.Text = "";
            txtGiaTri.Text = "";
            txtDieuKien.Text = "";

            txtID.ReadOnly = false;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string id = txtID.Text;
            string mota = txtMoTa.Text;
            string strGiaTri = txtGiaTri.Text;
            string strDieuKien = txtDieuKien.Text;

            if (!double.TryParse(strGiaTri, out double giaTri))
            {
                MessageBox.Show("Giá trị khuyến mãi phải là số!", "Lỗi");
                return;
            }

            double dieuKien = 0;
            if (!string.IsNullOrEmpty(strDieuKien))
            {
                if (!double.TryParse(strDieuKien, out dieuKien))
                {
                    MessageBox.Show("Điều kiện áp dụng phải là số!", "Lỗi");
                    return;
                }
            }
            if (KhuyenMaiDAL.Instance.SuaKhuyenMai(id, mota, giaTri, dieuKien))
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo");
                LoadListKhuyenMai();
                BtnReset_Click(null, null);
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi");
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string id = txtID.Text;

            if (MessageBox.Show($"Bạn có chắc muốn xóa khuyến mãi {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (KhuyenMaiDAL.Instance.XoaKhuyenMai(id))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    LoadListKhuyenMai();
                    BtnReset_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Lỗi");
                }
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string id = txtID.Text;
            string mota = txtMoTa.Text;
            string strGiaTri = txtGiaTri.Text;
            string strDieuKien = txtDieuKien.Text;

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(strGiaTri))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Giá trị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(strGiaTri, out double giaTri))
            {
                MessageBox.Show("Giá trị khuyến mãi phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double dieuKien = 0;
            if (!string.IsNullOrEmpty(strDieuKien))
            {
                if (!double.TryParse(strDieuKien, out dieuKien))
                {
                    MessageBox.Show("Điều kiện áp dụng phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (KhuyenMaiDAL.Instance.ThemKhuyenMai(id, mota, giaTri, dieuKien))
            {
                MessageBox.Show("Thêm thành công!", "Thông báo");
                LoadListKhuyenMai();
                BtnReset_Click(null, null);
            }
            else
            {
                MessageBox.Show("Thêm thất bại (Có thể trùng Mã ID)!", "Lỗi");
            }
        }

        private void DtgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgvKhuyenMai.Rows[e.RowIndex];

                txtID.Text = row.Cells["ID"].Value.ToString();
                txtMoTa.Text = row.Cells["MOTA"].Value.ToString();
                txtGiaTri.Text = row.Cells["GIATRI"].Value.ToString();
                txtDieuKien.Text = row.Cells["DIEUKIEN"].Value.ToString();

                txtID.ReadOnly = true;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void FrmQuanLyKhuyenMai_Load(object sender, EventArgs e)
        {
            LoadListKhuyenMai();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        private void LoadListKhuyenMai()
        {
            dtgvKhuyenMai.DataSource = KhuyenMaiDAL.Instance.GetListKhuyenMai();
            if (dtgvKhuyenMai.Columns.Count > 0)
            {
                dtgvKhuyenMai.Columns["ID"].HeaderText = "Mã KM";
                dtgvKhuyenMai.Columns["MOTA"].HeaderText = "Mô Tả";
                dtgvKhuyenMai.Columns["GIATRI"].HeaderText = "Giá Trị Giảm";

                if (dtgvKhuyenMai.Columns.Contains("DIEUKIEN"))
                {
                    dtgvKhuyenMai.Columns["DIEUKIEN"].HeaderText = "ĐK Áp Dụng (>=)";
                    dtgvKhuyenMai.Columns["DIEUKIEN"].DefaultCellStyle.Format = "N0";
                }
                dtgvKhuyenMai.Columns["GIATRI"].DefaultCellStyle.Format = "N0";
            }
        }
    }
}
