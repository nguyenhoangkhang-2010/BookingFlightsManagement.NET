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
using QuanLyBanVeMayBay.DTO;

namespace QuanLyBanVeMayBay.GUI
{
    public partial class frmDatVe: Form
    {
        string maChuyenBay;
        string maTaiKhoan; 
        string maKhachHang; 

        decimal giaCoBanHangVe = 0;
        decimal giaCoBanLoaiVe = 0;
        DataTable dtKhuyenMaiGoc;
        public frmDatVe(string maCB, string maTK)
        {
            InitializeComponent();
            this.maChuyenBay = maCB;
            this.maTaiKhoan = maTK;
            this.Load += FrmDatVe_Load;
            this.cboHangVe.SelectedIndexChanged += CboHangVe_SelectedIndexChanged;
            this.cboLoaiVe.SelectedIndexChanged += CboLoaiVe_SelectedIndexChanged;
            this.cboKhuyenMai.SelectedIndexChanged += CboKhuyenMai_SelectedIndexChanged;
            this.btnXacNhan.Click += BtnXacNhan_Click;
            this.btnChonGhe.Click += BtnChonGhe_Click;
        }

        private void CboKhuyenMai_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void BtnChonGhe_Click(object sender, EventArgs e)
        {
            frmChonGhe f = new frmChonGhe(maChuyenBay);

            if (f.ShowDialog() == DialogResult.OK)
            {
                txtGhe.Text = f.GheDaChon;
            }
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboHangVe.SelectedValue == null || cboLoaiVe.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Hạng vé và Loại vé!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtGhe.Text))
            {
                MessageBox.Show("Vui lòng bấm nút 'Chọn ghế' để chọn chỗ ngồi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
       
            string maDatVe = "DV" + DateTime.Now.ToString("ddHHmmss");
            string maVe = "V" + DateTime.Now.ToString("ddHHmmss");
            string maTT = "TT" + DateTime.Now.ToString("ddHHmmss");

            string maHangVe = cboHangVe.SelectedValue.ToString();
            string maLoaiVe = cboLoaiVe.SelectedValue.ToString();
            string maGhe = txtGhe.Text;

            string idKhuyenMai = "NULL";
            if (cboKhuyenMai.SelectedValue != null && cboKhuyenMai.SelectedItem is DataRowView rowKM)
            {
                idKhuyenMai = rowKM["ID"].ToString();
            }

            decimal tongTien = 0;
            if (lblTongTien.Tag != null)
            {
                tongTien = Convert.ToDecimal(lblTongTien.Tag);
            }

            bool ketQua = DatVeDAL.Instance.DatVeGiaoDich(maDatVe, maKhachHang, maChuyenBay, maVe, maHangVe, maLoaiVe, tongTien, maTT, maGhe);

            if (ketQua)
            {
                MessageBox.Show("ĐẶT VÉ THÀNH CÔNG!\nMã vé của bạn là: " + maVe, "Chúc mừng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close(); 
            }
            else
            {
                MessageBox.Show("Giao dịch thất bại! Có thể ghế này vừa bị người khác đặt. Vui lòng thử lại.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SinhMa(string tienTo)
        {
            return tienTo + DateTime.Now.ToString("ddHHmmss"); 
        }

        private void CboLoaiVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal tongGiaCoBan = LayGiaCoBan();
            LocKhuyenMai(tongGiaCoBan);
        }

        private void CboHangVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal tongGiaCoBan = LayGiaCoBan();
            LocKhuyenMai(tongGiaCoBan);
        }

        void LoadThongTinKhach()
        {
            string query = "SELECT * FROM KHACHHANG WHERE MaTk = '" + maTaiKhoan + "'";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                maKhachHang = dt.Rows[0]["MAKH"].ToString();
                txtHoTen.Text = dt.Rows[0]["HOTEN"].ToString();
                txtSDT.Text = dt.Rows[0]["SDT"].ToString();
            }
            else
            {
                MessageBox.Show("Lỗi: Không tìm thấy thông tin khách hàng liên kết với tài khoản này!");
                this.Close();
            }
        }

        private void TinhTongTien()
        {
            decimal tongTien = LayGiaCoBan();
            if (cboHangVe.SelectedValue == null || cboLoaiVe.SelectedValue == null)
            {
                lblTongTien.Text = "0 VND";
                lblTongTien.Tag = 0;
                return;
            }

            decimal giaGiam = 0;
            if (cboKhuyenMai.SelectedIndex != -1 && cboKhuyenMai.SelectedValue != null)
            {
                if (decimal.TryParse(cboKhuyenMai.SelectedValue.ToString(), out decimal val))
                {
                    giaGiam = val;
                }
            }

            decimal tongCuoi = tongTien - giaGiam;
            if (tongCuoi < 0) tongCuoi = 0;

            lblTongTien.Text = string.Format("{0:N0} VND", tongCuoi);
            lblTongTien.Tag = tongCuoi;
        }

        private decimal LayGiaCoBan()
        {
            decimal giaHang = 0;
            decimal giaLoai = 0;

            if (cboHangVe.SelectedValue != null && cboHangVe.SelectedItem is DataRowView rowHang)
            {
                giaHang = Convert.ToDecimal(rowHang["GIATIEN"]);
            }

            if (cboLoaiVe.SelectedValue != null && cboLoaiVe.SelectedItem is DataRowView rowLoai)
            {
                giaLoai = Convert.ToDecimal(rowLoai["GIATIEN"]);
            }

            giaCoBanHangVe = giaHang;
            giaCoBanLoaiVe = giaLoai;

            return giaHang + giaLoai;
        }

        private void LocKhuyenMai(decimal giaCoBan)
        {
            if (dtKhuyenMaiGoc == null || dtKhuyenMaiGoc.Rows.Count == 0) return;

            DataView dv = new DataView(dtKhuyenMaiGoc);
            string giaChuan = giaCoBan.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (giaCoBan == 0)
            {
                dv.RowFilter = "";
            }
            else
            {
                dv.RowFilter = $"Convert(ISNULL(DIEUKIEN, 0), 'System.Decimal') <= {giaChuan}";
            }
            object selectedValue = cboKhuyenMai.SelectedValue;

            cboKhuyenMai.SelectedIndexChanged -= CboKhuyenMai_SelectedIndexChanged;

            cboKhuyenMai.DataSource = dv;
            cboKhuyenMai.DisplayMember = "MOTA";
            cboKhuyenMai.ValueMember = "GIATRI";
            if (selectedValue != null)
            {
                cboKhuyenMai.SelectedValue = selectedValue;
            }
            if (cboKhuyenMai.SelectedIndex == -1)
            {
                cboKhuyenMai.SelectedIndex = -1;
                cboKhuyenMai.Text = "";
            }

            cboKhuyenMai.SelectedIndexChanged += CboKhuyenMai_SelectedIndexChanged;
            TinhTongTien();
        }

        void LoadComboboxData()
        {
            // Load Hạng Vé
            cboHangVe.DataSource = DatVeDAL.Instance.GetHangVe();
            cboHangVe.DisplayMember = "TENHANGVE";
            cboHangVe.ValueMember = "MAHANGVE";

            // Load Loại Vé
            cboLoaiVe.DataSource = DatVeDAL.Instance.GetLoaiVe();
            cboLoaiVe.DisplayMember = "TELOAIVE"; 
            cboLoaiVe.ValueMember = "MALOAIVE";

            //Load Khuyến mãi
            dtKhuyenMaiGoc = KhuyenMaiDAL.Instance.GetListKhuyenMai();
            LocKhuyenMai(0);
        }

        private void FrmDatVe_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1282, 1248);
            LoadThongTinKhach();
            LoadComboboxData();
        }
    }
}
