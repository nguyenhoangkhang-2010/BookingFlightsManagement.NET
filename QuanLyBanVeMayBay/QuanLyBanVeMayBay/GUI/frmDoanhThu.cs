using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyBanVeMayBay.DAL;

namespace QuanLyBanVeMayBay.GUI
{
    public partial class frmDoanhThu : Form
    {
        public frmDoanhThu()
        {
            InitializeComponent();
            this.Load += Frm_DoanhThu_Load;
            btnTKHV.Click += BtnTKHV_Click;
            btnTKHHK.Click += BtnTKHHK_Click;
            cboThang.SelectedIndexChanged += CboThang_SelectedIndexChanged;
            cboNam.SelectedIndexChanged += CboNam_SelectedIndexChanged;
        }

        private void Frm_DoanhThu_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1843, 1378);

            cboNgay.Items.Clear();
            for (int i = 1; i <= 31; i++) cboNgay.Items.Add(i);
            cboNgay.SelectedIndex = -1;

            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++) cboThang.Items.Add(i);
            cboThang.SelectedIndex = -1;

            cboNam.Items.Clear();
            for (int i = 2020; i <= DateTime.Now.Year; i++) cboNam.Items.Add(i);
            cboNam.SelectedIndex = -1;
        }

        private void CboThang_SelectedIndexChanged(object sender, EventArgs e) => UpdateDays();
        private void CboNam_SelectedIndexChanged(object sender, EventArgs e) => UpdateDays();

        private void UpdateDays()
        {
            if (cboThang.SelectedItem == null || cboNam.SelectedItem == null)
            {
                cboNgay.Items.Clear();
                return;
            }

            int month = int.Parse(cboThang.SelectedItem.ToString());
            int year = int.Parse(cboNam.SelectedItem.ToString());
            int daysInMonth = DateTime.DaysInMonth(year, month);

            int? selectedDay = cboNgay.SelectedItem != null ? int.Parse(cboNgay.SelectedItem.ToString()) : (int?)null;

            cboNgay.Items.Clear();
            for (int i = 1; i <= daysInMonth; i++) cboNgay.Items.Add(i);

            if (selectedDay.HasValue && selectedDay.Value <= daysInMonth)
                cboNgay.SelectedItem = selectedDay.Value;
            else
                cboNgay.SelectedIndex = -1;
        }

        private bool TryGetDateRange(out DateTime startDate, out DateTime endDate)
        {
            startDate = endDate = DateTime.MinValue;

            try
            {
                if (cboNgay.SelectedItem != null && cboThang.SelectedItem != null && cboNam.SelectedItem != null)
                {
                    int day = int.Parse(cboNgay.SelectedItem.ToString());
                    int month = int.Parse(cboThang.SelectedItem.ToString());
                    int year = int.Parse(cboNam.SelectedItem.ToString());
                    startDate = new DateTime(year, month, day);
                    endDate = startDate.AddDays(1);
                }
                else if (cboThang.SelectedItem != null && cboNam.SelectedItem != null)
                {
                    int month = int.Parse(cboThang.SelectedItem.ToString());
                    int year = int.Parse(cboNam.SelectedItem.ToString());
                    startDate = new DateTime(year, month, 1);
                    endDate = startDate.AddMonths(1);
                }
                else if (cboNam.SelectedItem != null)
                {
                    int year = int.Parse(cboNam.SelectedItem.ToString());
                    startDate = new DateTime(year, 1, 1);
                    endDate = startDate.AddYears(1);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn ít nhất tháng và năm để thống kê!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Ngày tháng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void BtnTKHV_Click(object sender, EventArgs e)
        {
            if (!TryGetDateRange(out DateTime startDate, out DateTime endDate)) return;

            DataTable dt = DoanhThuDAL.Instance.GetRevenueByTicket(startDate, endDate);
            LoadRevenueChart(chartHangVe, dt, "TENHANGVE", "DoanhThu", "Doanh thu theo hạng vé");
        }

        private void BtnTKHHK_Click(object sender, EventArgs e)
        {
            if (!TryGetDateRange(out DateTime startDate, out DateTime endDate)) return;

            DataTable dt = DoanhThuDAL.Instance.GetRevenueByAirline(startDate, endDate);
            LoadRevenueChart(chartHHK, dt, "TENHANG", "DoanhThu", "Doanh thu theo hãng hàng không");
        }

        private void LoadRevenueChart(Chart chart, DataTable dt, string xValue, string yValue, string chartTitle)
        {
            chart.Series.Clear();
            Series series = new Series(chartTitle)
            {
                ChartType = SeriesChartType.Column,
                XValueMember = xValue,
                YValueMembers = yValue,
                IsValueShownAsLabel = true
            };
            chart.Series.Add(series);
            chart.DataSource = dt;
            chart.DataBind();

            chart.ChartAreas[0].AxisX.Title = xValue;
            chart.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
        }
    }
}
