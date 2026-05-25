using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class TaiKhoanBLL
    {
        TaiKhoanDAL dal =
            new TaiKhoanDAL();

        // ================= LOAD =================

        public DataTable LayTaiKhoan()
        {
            return dal.LayTaiKhoan();
        }

        // ================= THÊM =================

        public string ThemTaiKhoan(
            TaiKhoanDTO tk
        )
        {
            if (
                tk.TenDangNhap == "" ||
                tk.MatKhau == "" ||
                tk.MaNV == "" ||
                tk.Quyen == ""
               )
            {
                return
                    "Vui lòng nhập đầy đủ dữ liệu";
            }

            int kq =
                dal.ThemTaiKhoan(tk);

            return kq > 0
                ? "Thêm tài khoản thành công"
                : "Thêm tài khoản thất bại";
        }

        // ================= SỬA =================

        public string SuaTaiKhoan(
            TaiKhoanDTO tk
        )
        {
            if (
                tk.TenDangNhap == ""
               )
            {
                return
                    "Vui lòng chọn tài khoản";
            }

            int kq =
                dal.SuaTaiKhoan(tk);

            return kq > 0
                ? "Sửa tài khoản thành công"
                : "Sửa tài khoản thất bại";
        }

        // ================= XÓA =================

        public string XoaTaiKhoan(
            string tenDangNhap
        )
        {
            if (
                tenDangNhap == ""
               )
            {
                return
                    "Vui lòng nhập tên đăng nhập";
            }

            int kq =
                dal.XoaTaiKhoan(
                    tenDangNhap
                );

            return kq > 0
                ? "Xóa tài khoản thành công"
                : "Xóa tài khoản thất bại";
        }

        // ================= TÌM KIẾM =================

        public string TimKiemTaiKhoan(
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
                    dal.LayTaiKhoan();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimKiemTaiKhoan(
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