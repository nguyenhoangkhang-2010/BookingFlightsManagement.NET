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
    public partial class frmChonGhe: Form
    {
        private string maChuyenBay;
        public string GheDaChon { get; private set; }
        public frmChonGhe(string maCB)
        {
            InitializeComponent();
            this.maChuyenBay = maCB;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load += FrmChonGhe_Load;
            this.btnXacNhan.Click += BtnXacNhan_Click;
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(GheDaChon))
            {
                MessageBox.Show("Vui lòng chọn một ghế!");
                return;
            }
            this.DialogResult = DialogResult.OK; 
            this.Close();
        }

        void LoadComboboxHangGhe()
        {
            DataTable dt = DatVeDAL.Instance.GetHangVe();

            DataRow dr = dt.NewRow();
            dr["MAHANGVE"] = "ALL";
            dr["TENHANGVE"] = "--- Tất cả ---";
            dt.Rows.InsertAt(dr, 0);

            cboLocHangGhe.DataSource = dt;
            cboLocHangGhe.DisplayMember = "TENHANGVE";
            cboLocHangGhe.ValueMember = "MAHANGVE";

            cboLocHangGhe.SelectedIndexChanged += CboLocHangGhe_SelectedIndexChanged;
        }

        void LoadSoDoGhe()
        {
            flpGhe.Controls.Clear(); 

            DataTable dtGhe = GheDAL.Instance.GetDanhSachGhe(maChuyenBay);
            string maHangLoc = cboLocHangGhe.SelectedValue.ToString();

            foreach (DataRow row in dtGhe.Rows)
            {
                string maGhe = row["MAGHE"].ToString();
                string trangThai = row["TRANGTHAI"].ToString();
                string maHangVe = row["MAHANGVE"].ToString();

                Button btnGhe = new Button();
                btnGhe.Text = maGhe;
                btnGhe.Width = 60;
                btnGhe.Height = 60;
                btnGhe.Margin = new Padding(5);
                btnGhe.FlatStyle = FlatStyle.Flat;
                btnGhe.Tag = maHangVe; 

                if (trangThai == "Đã đặt")
                {
                    btnGhe.BackColor = Color.FromArgb(149, 170, 179);
                    btnGhe.Enabled = false; 
                }
                else
                {
                    btnGhe.BackColor = Color.White; 
                    btnGhe.Cursor = Cursors.Hand;
                    btnGhe.Click += BtnGhe_Click;
                }

                if (maHangLoc != "ALL")
                {
                    if (maHangVe == maHangLoc)
                    {
                        btnGhe.FlatAppearance.BorderColor = Color.Red;
                        btnGhe.FlatAppearance.BorderSize = 2;
                    }
                    else
                    {
                        btnGhe.ForeColor = Color.Silver;
                    }
                }

                flpGhe.Controls.Add(btnGhe);
            }
        }

        private void BtnGhe_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            foreach (Control c in flpGhe.Controls)
            {
                if (c is Button && c.Enabled)
                {
                    c.BackColor = Color.White;
                }
            }

            btn.BackColor = Color.FromArgb(108, 140, 215);

            GheDaChon = btn.Text;
            lblGheDangChon.Text = "Đang chọn: " + GheDaChon;
        }

        private void CboLocHangGhe_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSoDoGhe();
        }

        private void FrmChonGhe_Load(object sender, EventArgs e)
        {
            LoadComboboxHangGhe();
            LoadSoDoGhe();
        }
    }
}
