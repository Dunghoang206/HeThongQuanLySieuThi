namespace QuanLySieuThi
{
    partial class QuanLyBaoCao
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart_DoanhThuTheoThang = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label_LoaiSanPhamBanChayNhat = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label_LoaiSanPhamBanItNhat = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label_TongDoanhThu = new System.Windows.Forms.Label();
            this.label_SoLuongHoaDonTrongNam = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart_DoanhThuTheoThang)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // chart_DoanhThuTheoThang
            // 
            chartArea2.Name = "ChartArea1";
            this.chart_DoanhThuTheoThang.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart_DoanhThuTheoThang.Legends.Add(legend2);
            this.chart_DoanhThuTheoThang.Location = new System.Drawing.Point(0, 3);
            this.chart_DoanhThuTheoThang.Name = "chart_DoanhThuTheoThang";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Biểu Đồ Doanh Thu Theo Loại Sản Phẩm";
            this.chart_DoanhThuTheoThang.Series.Add(series2);
            this.chart_DoanhThuTheoThang.Size = new System.Drawing.Size(537, 593);
            this.chart_DoanhThuTheoThang.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label_LoaiSanPhamBanChayNhat);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label_LoaiSanPhamBanItNhat);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label_TongDoanhThu);
            this.panel2.Controls.Add(this.label_SoLuongHoaDonTrongNam);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(554, 7);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(531, 599);
            this.panel2.TabIndex = 7;
            // 
            // label_LoaiSanPhamBanChayNhat
            // 
            this.label_LoaiSanPhamBanChayNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label_LoaiSanPhamBanChayNhat.Location = new System.Drawing.Point(255, 271);
            this.label_LoaiSanPhamBanChayNhat.Name = "label_LoaiSanPhamBanChayNhat";
            this.label_LoaiSanPhamBanChayNhat.Size = new System.Drawing.Size(243, 33);
            this.label_LoaiSanPhamBanChayNhat.TabIndex = 74;
            this.label_LoaiSanPhamBanChayNhat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(17, 271);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(243, 33);
            this.label6.TabIndex = 73;
            this.label6.Text = "Loại Sản Phẩm Bán Chạy Nhất :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_LoaiSanPhamBanItNhat
            // 
            this.label_LoaiSanPhamBanItNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label_LoaiSanPhamBanItNhat.Location = new System.Drawing.Point(255, 400);
            this.label_LoaiSanPhamBanItNhat.Name = "label_LoaiSanPhamBanItNhat";
            this.label_LoaiSanPhamBanItNhat.Size = new System.Drawing.Size(243, 33);
            this.label_LoaiSanPhamBanItNhat.TabIndex = 72;
            this.label_LoaiSanPhamBanItNhat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(17, 400);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(243, 33);
            this.label4.TabIndex = 71;
            this.label4.Text = "Loại Sản Phẩm Bán Ít Nhất :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_TongDoanhThu
            // 
            this.label_TongDoanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label_TongDoanhThu.Location = new System.Drawing.Point(255, 162);
            this.label_TongDoanhThu.Name = "label_TongDoanhThu";
            this.label_TongDoanhThu.Size = new System.Drawing.Size(243, 33);
            this.label_TongDoanhThu.TabIndex = 70;
            this.label_TongDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_SoLuongHoaDonTrongNam
            // 
            this.label_SoLuongHoaDonTrongNam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label_SoLuongHoaDonTrongNam.Location = new System.Drawing.Point(255, 67);
            this.label_SoLuongHoaDonTrongNam.Name = "label_SoLuongHoaDonTrongNam";
            this.label_SoLuongHoaDonTrongNam.Size = new System.Drawing.Size(243, 33);
            this.label_SoLuongHoaDonTrongNam.TabIndex = 69;
            this.label_SoLuongHoaDonTrongNam.Text = "\r\n";
            this.label_SoLuongHoaDonTrongNam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(17, 162);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 33);
            this.label1.TabIndex = 68;
            this.label1.Text = "Tổng Doanh Thu :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(17, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(243, 33);
            this.label2.TabIndex = 67;
            this.label2.Text = "Số Lượng Hóa Đơn Trong Năm :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.chart_DoanhThuTheoThang);
            this.panel1.Location = new System.Drawing.Point(8, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(540, 599);
            this.panel1.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(124, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(239, 33);
            this.label3.TabIndex = 68;
            this.label3.Text = "Biểu Đồ Doanh Thu Theo Tháng";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // QuanLyBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1092, 613);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Load += new System.EventHandler(this.QuanLyBaoCao_Load);
            this.Name = "QuanLyBaoCao";
            this.Text = "QuanLyBaoCao";
            ((System.ComponentModel.ISupportInitialize)(this.chart_DoanhThuTheoThang)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart_DoanhThuTheoThang;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_LoaiSanPhamBanChayNhat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label_LoaiSanPhamBanItNhat;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label_TongDoanhThu;
        private System.Windows.Forms.Label label_SoLuongHoaDonTrongNam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
    }
}