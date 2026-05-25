using System.Data;
using QuanLySieuThi.DAL;

namespace QuanLySieuThi.BLL
{
    public class ThongKeBLL
    {
        ThongKeDAL dal =
            new ThongKeDAL();

        // ================= THỐNG KÊ LOẠI =================

        public string ThongKeLoaiSanPham(
            out DataTable dt
        )
        {
            dt =
                dal.ThongKeLoaiSanPham();

            if (dt.Rows.Count > 0)
            {
                return
                    "Thống kê loại sản phẩm thành công";
            }

            return
                "Không có dữ liệu thống kê";
        }

        // ================= THỐNG KÊ DOANH THU =================

        public string ThongKeDoanhThuNam(
            out DataTable dt
        )
        {
            dt =
                dal.ThongKeDoanhThuNam();

            if (dt.Rows.Count > 0)
            {
                return
                    "Thống kê doanh thu năm thành công";
            }

            return
                "Không có dữ liệu thống kê";
        }
    }
}