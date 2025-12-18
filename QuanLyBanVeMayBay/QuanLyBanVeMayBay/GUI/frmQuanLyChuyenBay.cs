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
    public partial class frmQuanLyChuyenBay : Form
    {
        public frmQuanLyChuyenBay()
        {
            InitializeComponent();
            this.Load += FrmQuanLyChuyenBay_Load;
            this.dgvChuyenBay.CellClick += DgvChuyenBay_CellClick;
            this.btnThem.Click += BtnThem_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnLamMoi.Click += BtnLamMoi_Click;
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaCB.Text = "";
            txtMaCB.Enabled = true;

            numGhe.Value = 0;
            numPhut.Value = 0;
            dtpDi.Value = DateTime.Now;
            dtpDen.Value = DateTime.Now;

            if (cboTuyenBay.Items.Count > 0) cboTuyenBay.SelectedIndex = 0;
            if (cboHangBay.Items.Count > 0) cboHangBay.SelectedIndex = 0;
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCB.Text))
            {
                MessageBox.Show("Vui lòng chọn một chuyến bay để sửa!");
                return;
            }

            string maCB = txtMaCB.Text;
            string maTuyen = cboTuyenBay.SelectedValue.ToString();
            string maHang = cboHangBay.SelectedValue.ToString();
            int ghe = (int)numGhe.Value;
            int phut = (int)numPhut.Value;
            DateTime di = dtpDi.Value;
            DateTime den = dtpDen.Value;

            if (ChuyenBayDAL.Instance.SuaChuyenBay(maCB, maTuyen, maHang, ghe, phut, di, den))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                BtnLamMoi_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string maCB = txtMaCB.Text;
            if (string.IsNullOrWhiteSpace(maCB))
            {
                MessageBox.Show("Vui lòng chọn chuyến bay cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa chuyến bay " + maCB + "?\nCảnh báo: Không thể xóa nếu chuyến bay đã có vé bán ra.",
                                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (ChuyenBayDAL.Instance.XoaChuyenBay(maCB))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    BtnLamMoi_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Không thể xóa chuyến bay này vì dữ liệu đang được sử dụng (đã sinh ghế hoặc đã bán vé)!");
                }
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCB.Text)) { MessageBox.Show("Vui lòng nhập Mã Chuyến Bay!"); return; }
            if (cboTuyenBay.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Tuyến Bay!"); return; }
            if (cboHangBay.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Hãng Hàng Không!"); return; }

            if (dtpDen.Value <= dtpDi.Value)
            {
                MessageBox.Show("Ngày đến phải sau ngày xuất phát!");
                return;
            }

            string maCB = txtMaCB.Text;
            string maTuyen = cboTuyenBay.SelectedValue.ToString();
            string maHang = cboHangBay.SelectedValue.ToString();
            int ghe = (int)numGhe.Value;
            int phut = (int)numPhut.Value;
            DateTime di = dtpDi.Value;
            DateTime den = dtpDen.Value;


            if (ChuyenBayDAL.Instance.ThemChuyenBay(maCB, maTuyen, maHang, ghe, phut, di, den))
            {
                ChuyenBayDAL.Instance.TuDongSinhGhe(maCB, ghe);
                MessageBox.Show("Thêm chuyến bay thành công!");
                LoadData();
                BtnLamMoi_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Mã chuyến bay có thể đã tồn tại.");
            }
        }

        private void DgvChuyenBay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChuyenBay.Rows[e.RowIndex];

                txtMaCB.Text = row.Cells["MACHUYENBAY"].Value.ToString();


                cboTuyenBay.SelectedValue = row.Cells["MATUYENBAY"].Value.ToString();
                cboHangBay.SelectedValue = row.Cells["MAHANG"].Value.ToString();

                dtpDi.Value = Convert.ToDateTime(row.Cells["THOIGIANXUATPHAT"].Value);
                dtpDen.Value = Convert.ToDateTime(row.Cells["THOIGIANDEN"].Value);
                numGhe.Value = Convert.ToDecimal(row.Cells["SOLUONGGHE"].Value);
                numPhut.Value = Convert.ToDecimal(row.Cells["THOIGIANDUNG"].Value);

                txtMaCB.Enabled = false;
            }
        }

        void LoadData()
        {
            if (dgvChuyenBay.Columns["MATUYENBAY"] != null)
                dgvChuyenBay.Columns["MATUYENBAY"].Visible = false;

            if (dgvChuyenBay.Columns["MAHANG"] != null)
                dgvChuyenBay.Columns["MAHANG"].Visible = false;
            dgvChuyenBay.DataSource = ChuyenBayDAL.Instance.GetFullListChuyenBay();
        }
        void LoadCombobox()
        {
            string queryTuyenBay = @" SELECT 
                        TB.MATUYENBAY, 
                        (SBDi.TENSANBAY + ' - ' + SBDen.TENSANBAY) AS TenTuyenHienThi
                    FROM TUYENBAY TB
                    JOIN SANBAY SBDi ON TB.MASANBAYDI = SBDi.MASANBAY
                    JOIN SANBAY SBDen ON TB.MASANBAYDEN = SBDen.MASANBAY";

            DataTable dtTuyen = DataProvider.Instance.ExecuteQuery(queryTuyenBay);
            cboTuyenBay.DataSource = dtTuyen;
            cboTuyenBay.DisplayMember = "TenTuyenHienThi";
            cboTuyenBay.ValueMember = "MATUYENBAY";

            string queryHang = "SELECT MAHANG, TENHANG FROM HANGHANGKHONG";
            DataTable dtHang = DataProvider.Instance.ExecuteQuery(queryHang);
            cboHangBay.DataSource = dtHang;
            cboHangBay.DisplayMember = "TENHANG";
            cboHangBay.ValueMember = "MAHANG";
        }
        private void FrmQuanLyChuyenBay_Load(object sender, EventArgs e)
        {
            LoadCombobox();
            LoadData();

            numGhe.Maximum = 1000;
            numPhut.Maximum = 5000;
        }
    }
}
