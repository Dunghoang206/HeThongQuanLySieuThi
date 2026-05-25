using System.Data;
using QuanLySieuThi.DAL;

namespace QuanLySieuThi.BLL
{
    public class BaoCaoBLL
    {
        BaoCaoDAL dal =
            new BaoCaoDAL();

        // ================= ĐẾM HÓA ĐƠN =================

        public string DemHoaDon()
        {
            return
                dal.DemHoaDon();
        }

        // ================= TỔNG DOANH THU =================

        public string TongDoanhThu()
        {
            return
                dal.TongDoanhThu();
        }

        // ================= LOẠI BÁN CHẠY =================

        public string LoaiBanChay()
        {
            return
                dal.LoaiBanChay();
        }

        // ================= LOẠI BÁN ÍT =================

        public string LoaiBanIt()
        {
            return
                dal.LoaiBanIt();
        }

        // ================= DOANH THU THEO THÁNG =================

        public string DoanhThuTheoThang(
            out DataTable dt
        )
        {
            dt =
                dal.DoanhThuTheoThang();

            if (dt.Rows.Count > 0)
            {
                return
                    "Tải biểu đồ doanh thu thành công";
            }

            return
                "Không có dữ liệu doanh thu";
        }
    }
}