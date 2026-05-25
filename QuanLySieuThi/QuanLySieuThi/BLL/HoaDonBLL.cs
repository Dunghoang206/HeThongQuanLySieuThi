using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class HoaDonBLL
    {
        HoaDonDAL dal =
            new HoaDonDAL();

        // ================= LOAD =================
        public DataTable LayHoaDon()
        {
            return dal.LayHoaDon();
        }

        // ================= THÊM =================
        public string ThemHoaDon(
            HoaDonDTO hd
        )
        {
            if (
                string.IsNullOrEmpty(
                    hd.MaHD
                )
               )
            {
                return "Thiếu mã hóa đơn";
            }

            bool kq =
                dal.ThemHoaDon(hd);

            return kq
                ? "Thêm hóa đơn thành công"
                : "Thêm hóa đơn thất bại";
        }

        // ================= SỬA =================
        public string SuaHoaDon(
            HoaDonDTO hd
        )
        {
            if (
                string.IsNullOrEmpty(
                    hd.MaHD
                )
               )
            {
                return "Chưa chọn mã hóa đơn";
            }

            bool kq =
                dal.SuaHoaDon(hd);

            return kq
                ? "Sửa hóa đơn thành công"
                : "Sửa hóa đơn thất bại";
        }

        // ================= XOÁ =================
        public string XoaHoaDon(
            string maHD
        )
        {
            if (
                string.IsNullOrEmpty(
                    maHD
                )
               )
            {
                return "Chưa chọn mã hóa đơn";
            }

            bool kq =
                dal.XoaHoaDon(maHD);

            return kq
                ? "Xóa hóa đơn thành công"
                : "Xóa hóa đơn thất bại";
        }

        // ================= TÌM KIẾM =================
        public string TimKiemHoaDon(
            string tuKhoa,
            ref DataTable dt
        )
        {
            if (
                string.IsNullOrEmpty(
                    tuKhoa
                )
               )
            {
                dt = dal.LayHoaDon();

                return "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimKiemHoaDon(
                    tuKhoa
                );

            if (dt.Rows.Count > 0)
            {
                return "Tìm kiếm thành công";
            }

            return "Không tìm thấy dữ liệu";
        }
    }
}