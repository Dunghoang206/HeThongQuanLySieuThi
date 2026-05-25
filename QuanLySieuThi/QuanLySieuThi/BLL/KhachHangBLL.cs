using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class KhachHangBLL
    {
        KhachHangDAL dal =
            new KhachHangDAL();

        // ================= LOAD =================
        public DataTable Lay()
        {
            return dal.LayKhachHang();
        }

        // ================= THÊM =================
        public string Them(
            KhachHangDTO kh
        )
        {
            if (
                string.IsNullOrEmpty(
                    kh.MaKH
                )
               )
            {
                return
                    "Thiếu mã khách hàng";
            }

            if (
                string.IsNullOrEmpty(
                    kh.TenKH
                )
               )
            {
                return
                    "Thiếu tên khách hàng";
            }

            int kq =
                dal.ThemKhachHang(kh);

            return kq > 0
                ? "Thêm thành công"
                : "Thêm thất bại";
        }

        // ================= SỬA =================
        public string Sua(
            KhachHangDTO kh
        )
        {
            if (
                string.IsNullOrEmpty(
                    kh.MaKH
                )
               )
            {
                return
                    "Chưa chọn mã khách hàng";
            }

            int kq =
                dal.SuaKhachHang(kh);

            return kq > 0
                ? "Sửa thành công"
                : "Sửa thất bại";
        }

        // ================= XOÁ =================
        public string Xoa(
            string maKH
        )
        {
            if (
                string.IsNullOrEmpty(
                    maKH
                )
               )
            {
                return
                    "Chưa chọn mã khách hàng";
            }

            int kq =
                dal.XoaKhachHang(maKH);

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
                    dal.LayKhachHang();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimKiemKhachHang(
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