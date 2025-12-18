using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanVeMayBay.DAL;

namespace QuanLyBanVeMayBay.GUI
{
    public partial class frmDonHang : Form
    {
        public frmDonHang()
        {
            InitializeComponent();
            this.Load += FrmDonHang_Load;
            this.btnReset.Click += BtnReset_Click;
            this.btnTim.Click += BtnTim_Click;
            this.btnHuyDon.Click += BtnHuyDon_Click;
        }

        private void BtnHuyDon_Click(object sender, EventArgs e)
        {
            if (dgvDonHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần hủy!");
                return;
            }

            string maDon = dgvDonHang.SelectedRows[0].Cells["MADATVE"].Value.ToString();
            string trangThai = dgvDonHang.SelectedRows[0].Cells["TRANGTHAI"].Value.ToString();
            string maCB = dgvDonHang.SelectedRows[0].Cells["MACHUYENBAY"].Value.ToString();

            if (trangThai == "Đã hủy")
            {
                MessageBox.Show("Đơn hàng này đã bị hủy rồi!");
                return;
            }
            if (MessageBox.Show($"Bạn có chắc chắn muốn hủy đơn hàng {maDon}? \nHành động này sẽ trả lại ghế trống cho chuyến bay.",
                                "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (DonHangDAL.Instance.HuyDonHang(maDon, maCB))
                {
                    MessageBox.Show("Hủy đơn thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra khi hủy đơn!");
                }
            }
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
                dgvDonHang.DataSource = DonHangDAL.Instance.TimKiemDonHang(keyword);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            LoadData();
        }

        private void FrmDonHang_Load(object sender, EventArgs e)
        {
            LoadData();
            CustomizeGrid();
        }

        void LoadData()
        {
            dgvDonHang.DataSource = DonHangDAL.Instance.GetDanhSachDonHang();
        }

        void CustomizeGrid()
        {
            dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonHang.ReadOnly = true;

            if (dgvDonHang.Columns["MADATVE"] != null) dgvDonHang.Columns["MADATVE"].HeaderText = "Mã Đơn";
            if (dgvDonHang.Columns["HOTEN"] != null) dgvDonHang.Columns["HOTEN"].HeaderText = "Khách Hàng";
            if (dgvDonHang.Columns["SDT"] != null) dgvDonHang.Columns["SDT"].HeaderText = "SĐT";
            if (dgvDonHang.Columns["MACHUYENBAY"] != null) dgvDonHang.Columns["MACHUYENBAY"].HeaderText = "Chuyến Bay";

            if (dgvDonHang.Columns["TONGTIEN"] != null)
            {
                dgvDonHang.Columns["TONGTIEN"].HeaderText = "Tổng Tiền";
                dgvDonHang.Columns["TONGTIEN"].DefaultCellStyle.Format = "N0";
                dgvDonHang.Columns["TONGTIEN"].DefaultCellStyle.ForeColor = Color.Red;
            }

            if (dgvDonHang.Columns["MAKH"] != null) dgvDonHang.Columns["MAKH"].Visible = false;
        }
    }
}