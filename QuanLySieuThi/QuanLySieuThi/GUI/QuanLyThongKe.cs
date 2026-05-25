using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLySieuThi.BLL;

namespace QuanLySieuThi
{
    public partial class QuanLyThongKe : Form
    {
        public QuanLyThongKe()
        {
            InitializeComponent();
        }

        ThongKeBLL bll =
            new ThongKeBLL();

        // ================= LOAD THỐNG KÊ LOẠI =================

        void LoadThongKeLoaiSanPham()
        {
            DataTable dt;

            string thongBao =
                bll.ThongKeLoaiSanPham(
                    out dt
                );

            MessageBox.Show(
                thongBao
            );

            Chart_LoaiSanPham.Series.Clear();

            Chart_LoaiSanPham.ChartAreas[0]
                .AxisX.Interval = 1;

            Series s =
                new Series(
                    "Biểu Đồ Doanh Thu Theo Loại"
                );

            s.ChartType =
                SeriesChartType.Column;

            s.IsValueShownAsLabel =
                true;

            Chart_LoaiSanPham.Series.Add(s);

            foreach (DataRow row in dt.Rows)
            {
                s.Points.AddXY(
                    row["TenLoai"].ToString(),
                    Convert.ToDouble(
                        row["DoanhThu"]
                    )
                );
            }
        }

        // ================= LOAD THỐNG KÊ DOANH THU =================

        void LoadThongKeDoanhThuNam()
        {
            DataTable dt;

            string thongBao =
                bll.ThongKeDoanhThuNam(
                    out dt
                );

            MessageBox.Show(
                thongBao
            );

            Chart_DoanhThuNam.Series.Clear();

            Chart_DoanhThuNam.ChartAreas[0]
                .AxisX.Interval = 1;

            Series s =
                new Series(
                    "Biểu Đồ Doanh Thu Trong Năm"
                );

            s.ChartType =
                SeriesChartType.Line;

            s.BorderWidth =
                3;

            s.IsValueShownAsLabel =
                true;

            Chart_DoanhThuNam.Series.Add(s);

            foreach (DataRow row in dt.Rows)
            {
                s.Points.AddXY(
                    "Tháng " +
                    row["Thang"].ToString(),

                    Convert.ToDouble(
                        row["DoanhThu"]
                    )
                );
            }
        }

        // ================= FORM LOAD =================

        private void QuanLyThongKe_Load(
            object sender,
            EventArgs e
        )
        {
            LoadThongKeLoaiSanPham();

            LoadThongKeDoanhThuNam();
        }

        // ================= CLICK CHART =================

        private void Chart_LoaiSanPham_Click(
            object sender,
            EventArgs e
        )
        {

        }

        private void Chart_DoanhThuNam_Click(
            object sender,
            EventArgs e
        )
        {

        }
    }
}