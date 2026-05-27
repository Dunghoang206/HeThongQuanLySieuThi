using System.Data;
using System.Linq;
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
                string.IsNullOrWhiteSpace(
                    kh.MaKH
                )
            )
            {
                return
                    "Thiếu mã khách hàng";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.TenKH
                )
            )
            {
                return
                    "Thiếu tên khách hàng";
            }

            if (
                kh.GioiTinh != "Nam"
                && kh.GioiTinh != "Nữ"
            )
            {
                return
                    "Giới tính chỉ được nhập Nam hoặc Nữ";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.SDT
                )
            )
            {
                return
                    "Số điện thoại không được để trống";
            }

            if (
                !kh.SDT.StartsWith("0")
            )
            {
                return
                    "Số điện thoại phải bắt đầu từ số 0";
            }

            if (
                kh.SDT.Length > 11
            )
            {
                return
                    "Số điện thoại chỉ có tối đa 11 kí tự";
            }

            if (
                !kh.SDT.All(char.IsDigit)
            )
            {
                return
                    "Số điện thoại không được chứa chữ hay kí tự đặc biệt";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.DiaChi
                )
            )
            {
                return
                    "Địa chỉ không được để trống";
            }

            int kq =
                dal.ThemKhachHang(kh);

            if (kq > 0)
            {
                return
                    "Thêm thành công";
            }

            return
                "Thêm thất bại";
        }

        // ================= SỬA =================
        public string Sua(
            KhachHangDTO kh
        )
        {
            if (
                string.IsNullOrWhiteSpace(
                    kh.MaKH
                )
            )
            {
                return
                    "Chưa chọn khách hàng";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.TenKH
                )
            )
            {
                return
                    "Tên khách hàng không được để trống";
            }

            if (
                kh.GioiTinh != "Nam"
                && kh.GioiTinh != "Nữ"
            )
            {
                return
                    "Giới tính chỉ được nhập Nam hoặc Nữ";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.SDT
                )
            )
            {
                return
                    "Số điện thoại không được để trống";
            }

            if (
                !kh.SDT.StartsWith("0")
            )
            {
                return
                    "Số điện thoại phải bắt đầu từ số 0";
            }

            if (
                kh.SDT.Length > 11
            )
            {
                return
                    "Số điện thoại chỉ có tối đa 11 kí tự";
            }

            if (
                !kh.SDT.All(char.IsDigit)
            )
            {
                return
                    "Số điện thoại không được chứa chữ hay kí tự đặc biệt";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.DiaChi
                )
            )
            {
                return
                    "Địa chỉ không được để trống";
            }

            int kq =
                dal.SuaKhachHang(kh);

            if (kq > 0)
            {
                return
                    "Sửa thành công";
            }

            return
                "Sửa thất bại";
        }

        // ================= XOÁ =================
        public string Xoa(
            KhachHangDTO kh
        )
        {
            if (
                string.IsNullOrWhiteSpace(
                    kh.MaKH
                )
            )
            {
                return
                    "Chưa chọn mã khách hàng";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.TenKH
                )
            )
            {
                return
                    "Tên khách hàng không được để trống";
            }

            if (
                kh.GioiTinh != "Nam"
                && kh.GioiTinh != "Nữ"
            )
            {
                return
                    "Giới tính chỉ được nhập Nam hoặc Nữ";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.SDT
                )
            )
            {
                return
                    "Số điện thoại không được để trống";
            }

            if (
                !kh.SDT.StartsWith("0")
            )
            {
                return
                    "Số điện thoại phải bắt đầu từ số 0";
            }

            if (
                kh.SDT.Length > 11
            )
            {
                return
                    "Số điện thoại chỉ có tối đa 11 kí tự";
            }

            if (
                !kh.SDT.All(char.IsDigit)
            )
            {
                return
                    "Số điện thoại không được chứa chữ hay kí tự đặc biệt";
            }

            if (
                string.IsNullOrWhiteSpace(
                    kh.DiaChi
                )
            )
            {
                return
                    "Địa chỉ không được để trống";
            }

            int kq =
                dal.XoaKhachHang(kh.MaKH);

            if (kq > 0)
            {
                return
                    "Xóa thành công";
            }

            return
                "Xóa thất bại";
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