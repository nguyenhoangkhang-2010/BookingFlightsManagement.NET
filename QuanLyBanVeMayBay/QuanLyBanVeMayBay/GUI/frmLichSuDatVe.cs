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
    public partial class frmLichSuDatVe: Form
    {
        private string maTaiKhoan;
        public frmLichSuDatVe(string maTK)
        {
            InitializeComponent();
            this.maTaiKhoan = maTK;
            this.Load += FrmLichSuDatVe_Load;
            this.btnHuyVe.Click += BtnHuyVe_Click;
        }

        private void BtnHuyVe_Click(object sender, EventArgs e)
        {
            if (dgvLichSu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một vé để hủy!");
                return;
            }

            DataGridViewRow row = dgvLichSu.SelectedRows[0];
            string trangThai = row.Cells["TRANGTHAI"].Value.ToString();
            string maVe = row.Cells["MAVE"].Value.ToString();
            string maCB = row.Cells["MACHUYENBAY"].Value.ToString();
            string maGhe = row.Cells["MAGHE"].Value.ToString();
            DateTime ngayBay = Convert.ToDateTime(row.Cells["THOIGIANXUATPHAT"].Value);

            if (trangThai == "Đã hủy")
            {
                MessageBox.Show("Vé này đã bị hủy trước đó!");
                return;
            }

            if (ngayBay < DateTime.Now)
            {
                MessageBox.Show("Chuyến bay đã cất cánh, không thể hủy vé!");
                return;
            }

            DialogResult r = MessageBox.Show($"Bạn có chắc chắn muốn hủy vé {maVe} (Ghế {maGhe}) không?\nThao tác này không thể hoàn tác.",
                                             "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                if (LichSuDAL.Instance.HuyVe(maVe, maCB, maGhe))
                {
                    MessageBox.Show("Hủy vé thành công!");
                    LoadData(); 
                }
                else
                {
                    MessageBox.Show("Hủy vé thất bại! Vui lòng thử lại.");
                }
            }
        }

        void LoadData()
        {
            DataTable dt = LichSuDAL.Instance.GetLichSuDatVe(maTaiKhoan);
            dgvLichSu.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                dgvLichSu.Columns["MAVE"].HeaderText = "Mã Vé";
                dgvLichSu.Columns["MACHUYENBAY"].HeaderText = "Chuyến Bay";
                dgvLichSu.Columns["HangBay"].HeaderText = "Hãng";
                dgvLichSu.Columns["NoiDi"].HeaderText = "Nơi Đi";
                dgvLichSu.Columns["NoiDen"].HeaderText = "Nơi Đến";
                dgvLichSu.Columns["THOIGIANXUATPHAT"].HeaderText = "Ngày Bay";
                dgvLichSu.Columns["MAGHE"].HeaderText = "Ghế";
                dgvLichSu.Columns["GIATIEN"].HeaderText = "Giá Tiền";
                dgvLichSu.Columns["GIATIEN"].DefaultCellStyle.Format = "N0"; 
                dgvLichSu.Columns["NGAYDAT"].HeaderText = "Ngày Mua";
                dgvLichSu.Columns["TRANGTHAI"].HeaderText = "Trạng Thái";
            }
        }
        private void FrmLichSuDatVe_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
