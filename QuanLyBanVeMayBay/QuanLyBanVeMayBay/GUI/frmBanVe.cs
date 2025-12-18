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
    public partial class frmBanVe: Form
    {
        private bool isLoading = true;
        private string maTaiKhoanHienTai;
        public frmBanVe(string maTK)
        {
            InitializeComponent();

            SetupUI();
            this.maTaiKhoanHienTai = maTK;
            this.Load += FrmBanVe_Load;

            this.btnTimKiem.Click += BtnTimKiem_Click;
            this.cboSanBayDi.SelectedIndexChanged += CboSanBayDi_SelectedIndexChanged;
            this.btnDatLai.Click += BtnDatLai_Click;
            this.dgvChuyenBay.CellClick += DgvChuyenBay_CellClick;
            this.btnXemChiTiet.Click += BtnXemChiTiet_Click;
            this.btnDatVe.Click += BtnDatVe_Click;
        }

        private void BtnDatVe_Click(object sender, EventArgs e)
        {
            if (dgvChuyenBay.SelectedRows.Count > 0)
            {
                string maCB = dgvChuyenBay.SelectedRows[0].Cells["MACHUYENBAY"].Value.ToString();

                frmDatVe f = new frmDatVe(maCB, maTaiKhoanHienTai);
                f.ShowDialog(this);

                LoadGoiYChuyenBay();
            }
        }

        private void BtnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvChuyenBay.SelectedRows.Count > 0)
            {
                string maCB = dgvChuyenBay.SelectedRows[0].Cells["MACHUYENBAY"].Value.ToString();

                frmChiTietChuyenBay f = new frmChiTietChuyenBay(maCB, maTaiKhoanHienTai);

                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    LoadGoiYChuyenBay();
                }
            }
        }

        private void DgvChuyenBay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvChuyenBay.Rows[e.RowIndex].Selected = true;

                btnXemChiTiet.Enabled = true;
            }
        }

        private void BtnDatLai_Click(object sender, EventArgs e)
        {
            dtpNgayBay.Value = DateTime.Now;

            if (cboSanBayDi.Items.Count > 0)
            {
                cboSanBayDi.SelectedIndex = 0;
            }
            LoadGoiYChuyenBay();
            btnXemChiTiet.Enabled = false;
        }

        private void FrmBanVe_Load(object sender, EventArgs e)
        {
            isLoading = true; 

            LoadSanBayDi();
            LoadGoiYChuyenBay(); 

            isLoading = false;
        }

        private void SetupUI()
        {
            dtpNgayBay.Format = DateTimePickerFormat.Custom;
            dtpNgayBay.CustomFormat = "dd/MM/yyyy";
            dtpNgayBay.Value = DateTime.Now;
            dtpNgayBay.MinDate = DateTime.Now;
        }

        private void LoadSanBayDi()
        {
            DataTable dt = SanBayDAL.Instance.GetListSanBay();
            cboSanBayDi.DataSource = dt;
            cboSanBayDi.DisplayMember = "TENSANBAY";
            cboSanBayDi.ValueMember = "MASANBAY";

            if (dt.Rows.Count > 0)
            {
                cboSanBayDi.SelectedIndex = 0;
                LoadSanBayDen(cboSanBayDi.SelectedValue.ToString());
            }
        }

        private void LoadSanBayDen(string maSanBayDi)
        {
            DataTable dt = SanBayDAL.Instance.GetSanBayDen(maSanBayDi);

            if (dt.Rows.Count > 0)
            {
                cboSanBayDen.DataSource = dt;
                cboSanBayDen.DisplayMember = "TENSANBAY";
                cboSanBayDen.ValueMember = "MASANBAY";
                cboSanBayDen.Enabled = true;
            }
            else
            {
                cboSanBayDen.DataSource = null;
                cboSanBayDen.Text = "";
                cboSanBayDen.Enabled = false;
            }
        }

        private void LoadGoiYChuyenBay()
        {
            DataTable dt = ChuyenBayDAL.Instance.GetUpcomingFlights();
            HienThiLenLuoi(dt);
        }

        private void HienThiLenLuoi(DataTable dt)
        {
            dgvChuyenBay.DataSource = dt;

            if (dt != null && dt.Rows.Count > 0)
            {
                dgvChuyenBay.Columns["MACHUYENBAY"].HeaderText = "Mã Chuyến";
                dgvChuyenBay.Columns["TENHANG"].HeaderText = "Hãng Hàng Không";
                dgvChuyenBay.Columns["SanBayDi"].HeaderText = "Điểm Đi";
                dgvChuyenBay.Columns["SanBayDen"].HeaderText = "Điểm Đến";

                dgvChuyenBay.Columns["THOIGIANXUATPHAT"].HeaderText = "Giờ Khởi Hành";
                dgvChuyenBay.Columns["THOIGIANXUATPHAT"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"; 

                dgvChuyenBay.Columns["THOIGIANDEN"].HeaderText = "Giờ Hạ Cánh";
                dgvChuyenBay.Columns["THOIGIANDEN"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                dgvChuyenBay.Columns["SOLUONGGHE"].HeaderText = "Ghế Trống";
                dgvChuyenBay.Columns["THOIGIANDUNG"].HeaderText = "Thời gian bay (phút)";

                
                dgvChuyenBay.ReadOnly = true; 
            }
        }
        private void CboSanBayDi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return; 

            if (cboSanBayDi.SelectedValue != null)
            {
                string maDi = "";
                if (cboSanBayDi.SelectedValue is DataRowView row)
                    maDi = row["MASANBAY"].ToString();
                else
                    maDi = cboSanBayDi.SelectedValue.ToString();

                LoadSanBayDen(maDi);
            }
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            if (cboSanBayDi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn điểm đi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboSanBayDen.SelectedValue == null || cboSanBayDen.Enabled == false)
            {
                MessageBox.Show("Vui lòng chọn điểm đến (Hoặc không có tuyến bay phù hợp)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDi = cboSanBayDi.SelectedValue.ToString();
            string maDen = cboSanBayDen.SelectedValue.ToString();
            DateTime ngayDi = dtpNgayBay.Value;

            DataTable result = ChuyenBayDAL.Instance.SearchChuyenBay(maDi, maDen, ngayDi);

            if (result.Rows.Count > 0)
            {
                HienThiLenLuoi(result);
            }
            else
            {
                dgvChuyenBay.DataSource = null;
                MessageBox.Show("Rất tiếc, không tìm thấy chuyến bay nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
