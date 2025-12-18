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
    public partial class frmChiTietChuyenBay: Form
    {
        private string maChuyenBay;
        private string maTaiKhoan;
        public frmChiTietChuyenBay(string maCB, string maTK)
        {
            InitializeComponent();
            this.maChuyenBay = maCB;
            this.maTaiKhoan = maTK;
            this.Load += FrmChiTietChuyenBay_Load;
            this.btnDong.Click += BtnDong_Click;
            this.btnDatVe.Click += BtnDatVe_Click;
        }

        private void BtnDatVe_Click(object sender, EventArgs e)
        {
            frmDatVe f = new frmDatVe(maChuyenBay, maTaiKhoan);

            this.Hide();

            if (f.ShowDialog() == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            else
            {
                this.Show();
            }
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            this.Close();  
        }

        void LoadData()
        {
            DataTable dt = ChuyenBayDAL.Instance.GetChuyenBayByMa(maChuyenBay);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];

                lblMaCB.Text = r["MACHUYENBAY"].ToString();
                lblHang.Text = r["TENHANG"].ToString();

                // Điểm đi
                lblSanBayDi.Text = r["SanBayDi"].ToString();
                lblTPDi.Text = r["TP_Di"].ToString(); 
                DateTime di = (DateTime)r["THOIGIANXUATPHAT"];
                lblGioDi.Text = di.ToString("HH:mm");
                lblNgayDi.Text = di.ToString("dd/MM/yyyy");

                // Điểm đến
                lblSanBayDen.Text = r["SanBayDen"].ToString();
                lblTPDen.Text = r["TP_Den"].ToString();
                DateTime den = (DateTime)r["THOIGIANDEN"];
                lblGioDen.Text = den.ToString("HH:mm");
                lblNgayDen.Text = den.ToString("dd/MM/yyyy");

                // Thời gian bay
                lblThoiGianBay.Text = r["THOIGIANDUNG"].ToString() + " phút";
            }
        }

        private void FrmChiTietChuyenBay_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
