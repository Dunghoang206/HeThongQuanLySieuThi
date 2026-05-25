using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLySieuThi.BLL;

namespace QuanLySieuThi
{
    public partial class QuanLyBaoCao : Form
    {
        public QuanLyBaoCao()
        {
            InitializeComponent();
        }

        BaoCaoBLL bll =
            new BaoCaoBLL();

        // ================= LOAD SỐ LƯỢNG HÓA ĐƠN =================

        void LoadSoLuongHoaDon()
        {
            label_SoLuongHoaDonTrongNam.Text =
                bll.DemHoaDon();
        }

        // ================= LOAD TỔNG DOANH THU =================

        void LoadTongDoanhThu()
        {
            label_TongDoanhThu.Text =
                bll.TongDoanhThu();
        }

        // ================= LOAD LOẠI BÁN CHẠY =================

        void LoadLoaiBanChay()
        {
            label_LoaiSanPhamBanChayNhat.Text =
                bll.LoaiBanChay();
        }

        // ================= LOAD LOẠI BÁN ÍT =================

        void LoadLoaiBanIt()
        {
            label_LoaiSanPhamBanItNhat.Text =
                bll.LoaiBanIt();
        }

        // ================= LOAD CHART =================

        void LoadChartDoanhThu()
        {
            DataTable dt;

            MessageBox.Show(
                bll.DoanhThuTheoThang(
                    out dt
                )
            );

            chart_DoanhThuTheoThang
                .Series.Clear();

            chart_DoanhThuTheoThang
                .ChartAreas[0]
                .AxisX.Interval = 1;

            Series s =
                new Series(
                    "Biểu Đồ Doanh Thu Theo Tháng"
                );

            s.ChartType =
                SeriesChartType.Pie;

            s.IsValueShownAsLabel =
                true;

            chart_DoanhThuTheoThang
                .Series.Add(s);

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

        private void QuanLyBaoCao_Load(
            object sender,
            EventArgs e
        )
        {
            LoadSoLuongHoaDon();

            LoadTongDoanhThu();

            LoadLoaiBanChay();

            LoadLoaiBanIt();

            LoadChartDoanhThu();
        }
    }
}