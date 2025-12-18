namespace QuanLyBanVeMayBay.GUI
{
    partial class frmDoanhThu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDoanhThu));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTimKiemDoanhThu = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cboNam = new System.Windows.Forms.ComboBox();
            this.cboThang = new System.Windows.Forms.ComboBox();
            this.cboNgay = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTKHHK = new System.Windows.Forms.Button();
            this.btnTKHV = new System.Windows.Forms.Button();
            this.btnThoatChucNang = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lalBanVeMayBay = new System.Windows.Forms.Label();
            this.chartHangVe = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartHHK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHangVe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHHK)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTimKiemDoanhThu
            // 
            this.lblTimKiemDoanhThu.AutoSize = true;
            this.lblTimKiemDoanhThu.Location = new System.Drawing.Point(5, 206);
            this.lblTimKiemDoanhThu.Name = "lblTimKiemDoanhThu";
            this.lblTimKiemDoanhThu.Size = new System.Drawing.Size(250, 25);
            this.lblTimKiemDoanhThu.TabIndex = 1;
            this.lblTimKiemDoanhThu.Text = "Tìm doanh thu theo ngày";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 605);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(244, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "Tìm doanh thu theo năm";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 406);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Tìm doanh thu theo tháng";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.Controls.Add(this.cboNam);
            this.panel1.Controls.Add(this.cboThang);
            this.panel1.Controls.Add(this.cboNgay);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnTKHHK);
            this.panel1.Controls.Add(this.btnTKHV);
            this.panel1.Controls.Add(this.btnThoatChucNang);
            this.panel1.Controls.Add(this.lblTimKiemDoanhThu);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 74);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(271, 1299);
            this.panel1.TabIndex = 87;
            // 
            // cboNam
            // 
            this.cboNam.FormattingEnabled = true;
            this.cboNam.Location = new System.Drawing.Point(34, 648);
            this.cboNam.Name = "cboNam";
            this.cboNam.Size = new System.Drawing.Size(177, 33);
            this.cboNam.TabIndex = 97;
            // 
            // cboThang
            // 
            this.cboThang.FormattingEnabled = true;
            this.cboThang.Location = new System.Drawing.Point(34, 453);
            this.cboThang.Name = "cboThang";
            this.cboThang.Size = new System.Drawing.Size(177, 33);
            this.cboThang.TabIndex = 96;
            // 
            // cboNgay
            // 
            this.cboNgay.FormattingEnabled = true;
            this.cboNgay.Location = new System.Drawing.Point(34, 250);
            this.cboNgay.Name = "cboNgay";
            this.cboNgay.Size = new System.Drawing.Size(177, 33);
            this.cboNgay.TabIndex = 95;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(41, 1084);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(182, 25);
            this.label4.TabIndex = 94;
            this.label4.Text = "Hãng hàng không";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(100, 935);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 25);
            this.label2.TabIndex = 93;
            this.label2.Text = "Hạng vé";
            // 
            // btnTKHHK
            // 
            this.btnTKHHK.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTKHHK.BackgroundImage")));
            this.btnTKHHK.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTKHHK.FlatAppearance.BorderSize = 0;
            this.btnTKHHK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTKHHK.Location = new System.Drawing.Point(88, 978);
            this.btnTKHHK.Margin = new System.Windows.Forms.Padding(6);
            this.btnTKHHK.Name = "btnTKHHK";
            this.btnTKHHK.Size = new System.Drawing.Size(82, 78);
            this.btnTKHHK.TabIndex = 92;
            this.btnTKHHK.UseVisualStyleBackColor = true;
            // 
            // btnTKHV
            // 
            this.btnTKHV.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTKHV.BackgroundImage")));
            this.btnTKHV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTKHV.FlatAppearance.BorderSize = 0;
            this.btnTKHV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTKHV.Location = new System.Drawing.Point(88, 826);
            this.btnTKHV.Margin = new System.Windows.Forms.Padding(6);
            this.btnTKHV.Name = "btnTKHV";
            this.btnTKHV.Size = new System.Drawing.Size(82, 78);
            this.btnTKHV.TabIndex = 91;
            this.btnTKHV.UseVisualStyleBackColor = true;
            // 
            // btnThoatChucNang
            // 
            this.btnThoatChucNang.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnThoatChucNang.BackgroundImage")));
            this.btnThoatChucNang.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnThoatChucNang.FlatAppearance.BorderSize = 0;
            this.btnThoatChucNang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoatChucNang.Location = new System.Drawing.Point(88, 1177);
            this.btnThoatChucNang.Margin = new System.Windows.Forms.Padding(6);
            this.btnThoatChucNang.Name = "btnThoatChucNang";
            this.btnThoatChucNang.Size = new System.Drawing.Size(82, 78);
            this.btnThoatChucNang.TabIndex = 84;
            this.btnThoatChucNang.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkCyan;
            this.panel2.Controls.Add(this.lalBanVeMayBay);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2103, 74);
            this.panel2.TabIndex = 88;
            // 
            // lalBanVeMayBay
            // 
            this.lalBanVeMayBay.AutoSize = true;
            this.lalBanVeMayBay.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lalBanVeMayBay.Location = new System.Drawing.Point(635, 9);
            this.lalBanVeMayBay.Name = "lalBanVeMayBay";
            this.lalBanVeMayBay.Size = new System.Drawing.Size(277, 61);
            this.lalBanVeMayBay.TabIndex = 85;
            this.lalBanVeMayBay.Text = "Doanh thu";
            // 
            // chartHangVe
            // 
            chartArea1.Name = "ChartArea1";
            this.chartHangVe.ChartAreas.Add(chartArea1);
            this.chartHangVe.Dock = System.Windows.Forms.DockStyle.Top;
            legend1.Name = "Legend1";
            this.chartHangVe.Legends.Add(legend1);
            this.chartHangVe.Location = new System.Drawing.Point(271, 74);
            this.chartHangVe.Name = "chartHangVe";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartHangVe.Series.Add(series1);
            this.chartHangVe.Size = new System.Drawing.Size(1832, 606);
            this.chartHangVe.TabIndex = 89;
            this.chartHangVe.Text = "chart1";
            // 
            // chartHHK
            // 
            chartArea2.Name = "ChartArea1";
            this.chartHHK.ChartAreas.Add(chartArea2);
            this.chartHHK.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.chartHHK.Legends.Add(legend2);
            this.chartHHK.Location = new System.Drawing.Point(271, 680);
            this.chartHHK.Name = "chartHHK";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartHHK.Series.Add(series2);
            this.chartHHK.Size = new System.Drawing.Size(1832, 693);
            this.chartHHK.TabIndex = 90;
            this.chartHHK.Text = "chart2";
            // 
            // frmDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2103, 1373);
            this.Controls.Add(this.chartHHK);
            this.Controls.Add(this.chartHangVe);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "frmDoanhThu";
            this.Text = "frmDoanhThu";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHangVe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHHK)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTimKiemDoanhThu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnThoatChucNang;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cboNam;
        private System.Windows.Forms.ComboBox cboThang;
        private System.Windows.Forms.ComboBox cboNgay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnTKHHK;
        private System.Windows.Forms.Button btnTKHV;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lalBanVeMayBay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHangVe;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHHK;
    }
}