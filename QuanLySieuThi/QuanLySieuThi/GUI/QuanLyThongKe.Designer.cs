namespace QuanLySieuThi
{
    partial class QuanLyThongKe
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Chart_LoaiSanPham = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Chart_DoanhThuNam = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Chart_LoaiSanPham)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Chart_DoanhThuNam)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Chart_LoaiSanPham);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(540, 599);
            this.panel1.TabIndex = 2;
            // 
            // Chart_LoaiSanPham
            // 
            chartArea1.Name = "ChartArea1";
            this.Chart_LoaiSanPham.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.Chart_LoaiSanPham.Legends.Add(legend1);
            this.Chart_LoaiSanPham.Location = new System.Drawing.Point(3, 3);
            this.Chart_LoaiSanPham.Name = "Chart_LoaiSanPham";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Biểu Đồ Doanh Thu Theo Loại Sản Phẩm";
            this.Chart_LoaiSanPham.Series.Add(series1);
            this.Chart_LoaiSanPham.Size = new System.Drawing.Size(534, 593);
            this.Chart_LoaiSanPham.TabIndex = 1;
            this.Chart_LoaiSanPham.Click += new System.EventHandler(this.Chart_LoaiSanPham_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.Chart_DoanhThuNam);
            this.panel2.Location = new System.Drawing.Point(558, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(531, 599);
            this.panel2.TabIndex = 3;
            // 
            // Chart_DoanhThuNam
            // 
            chartArea2.Name = "ChartArea1";
            this.Chart_DoanhThuNam.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.Chart_DoanhThuNam.Legends.Add(legend2);
            this.Chart_DoanhThuNam.Location = new System.Drawing.Point(1, 5);
            this.Chart_DoanhThuNam.Name = "Chart_DoanhThuNam";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "Biểu Đồ Doanh Thu Trong Năm";
            this.Chart_DoanhThuNam.Series.Add(series2);
            this.Chart_DoanhThuNam.Size = new System.Drawing.Size(529, 588);
            this.Chart_DoanhThuNam.TabIndex = 3;
            this.Chart_DoanhThuNam.Text = "chart2";
            this.Chart_DoanhThuNam.Click += new System.EventHandler(this.Chart_DoanhThuNam_Click);
            // 
            // QuanLyThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1092, 613);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "QuanLyThongKe";
            this.Text = "QuanLyThongKe";
            this.Load += new System.EventHandler(this.QuanLyThongKe_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Chart_LoaiSanPham)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Chart_DoanhThuNam)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart Chart_LoaiSanPham;
        private System.Windows.Forms.DataVisualization.Charting.Chart Chart_DoanhThuNam;
    }
}