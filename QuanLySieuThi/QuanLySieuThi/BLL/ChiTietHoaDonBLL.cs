// ================= BLL =================

using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class ChiTietHoaDonBLL
    {
        ChiTietHoaDonDAL dal =
            new ChiTietHoaDonDAL();

        // ================= LOAD =================

        public DataTable Lay()
        {
            return dal.LayChiTietHoaDon();
        }

        // ================= THÊM =================

        public string Them(
            ChiTietHoaDonDTO ct
        )
        {
            if (
                string.IsNullOrEmpty(
                    ct.MaCTHD
                )
               )
            {
                return
                    "Thiếu mã chi tiết hóa đơn";
            }

            if (
                string.IsNullOrEmpty(
                    ct.MaHD
                )
               )
            {
                return
                    "Thiếu mã hóa đơn";
            }

            if (
                string.IsNullOrEmpty(
                    ct.MaSP
                )
               )
            {
                return
                    "Thiếu mã sản phẩm";
            }

            if (ct.SoLuong <= 0)
            {
                return
                    "Số lượng phải > 0";
            }

            int kq =
                dal.ThemChiTietHoaDon(
                    ct
                );

            return kq > 0
                ? "Thêm thành công"
                : "Thêm thất bại";
        }

        // ================= SỬA =================

        public string Sua(
            ChiTietHoaDonDTO ct
        )
        {
            if (
                string.IsNullOrEmpty(
                    ct.MaCTHD
                )
               )
            {
                return
                    "Thiếu mã chi tiết hóa đơn";
            }

            if (ct.SoLuong <= 0)
            {
                return
                    "Số lượng phải > 0";
            }

            int kq =
                dal.SuaChiTietHoaDon(
                    ct
                );

            return kq > 0
                ? "Sửa thành công"
                : "Sửa thất bại";
        }

        // ================= XÓA =================

        public string Xoa(
            string maCTHD
        )
        {
            if (
                string.IsNullOrEmpty(
                    maCTHD
                )
               )
            {
                return
                    "Chưa chọn mã";
            }

            int kq =
                dal.XoaChiTietHoaDon(
                    maCTHD
                );

            return kq > 0
                ? "Xóa thành công"
                : "Xóa thất bại";
        }

        // ================= TÌM KIẾM =================

        public string TimKiem(
            string tuKhoa,
            out DataTable dt
        )
        {
            if (
                string.IsNullOrEmpty(
                    tuKhoa
                )
               )
            {
                dt =
                    dal.LayChiTietHoaDon();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimChiTietHoaDon(
                    tuKhoa
                );

            if (dt.Rows.Count > 0)
            {
                return
                    "Tìm kiếm thành công";
            }

            return
                "Không tìm thấy dữ liệu";
        }
    }
}