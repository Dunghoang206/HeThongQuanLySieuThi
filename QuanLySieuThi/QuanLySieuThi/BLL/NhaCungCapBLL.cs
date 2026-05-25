using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class NhaCungCapBLL
    {
        NhaCungCapDAL dal =
            new NhaCungCapDAL();

        // ================= LOAD =================

        public DataTable LayNhaCungCap()
        {
            return dal.LayNhaCungCap();
        }

        // ================= THÊM =================

        public string ThemNhaCungCap(
            NhaCungCapDTO ncc
        )
        {
            if (
                string.IsNullOrEmpty(
                    ncc.MaNCC
                )
               )
            {
                return
                    "Thiếu mã nhà cung cấp";
            }

            if (
                string.IsNullOrEmpty(
                    ncc.TenNCC
                )
               )
            {
                return
                    "Thiếu tên nhà cung cấp";
            }

            int kq =
                dal.ThemNhaCungCap(
                    ncc
                );

            return
                kq > 0
                ? "Thêm nhà cung cấp thành công"
                : "Thêm nhà cung cấp thất bại";
        }

        // ================= SỬA =================

        public string SuaNhaCungCap(
            NhaCungCapDTO ncc
        )
        {
            if (
                string.IsNullOrEmpty(
                    ncc.MaNCC
                )
               )
            {
                return
                    "Chưa chọn nhà cung cấp";
            }

            int kq =
                dal.SuaNhaCungCap(
                    ncc
                );

            return
                kq > 0
                ? "Sửa nhà cung cấp thành công"
                : "Sửa nhà cung cấp thất bại";
        }

        // ================= XÓA =================

        public string XoaNhaCungCap(
            string maNCC
        )
        {
            if (
                string.IsNullOrEmpty(
                    maNCC
                )
               )
            {
                return
                    "Chưa chọn mã nhà cung cấp";
            }

            int kq =
                dal.XoaNhaCungCap(
                    maNCC
                );

            return
                kq > 0
                ? "Xóa nhà cung cấp thành công"
                : "Xóa nhà cung cấp thất bại";
        }

        // ================= TÌM KIẾM =================

        public string TimKiemNhaCungCap(
            string tuKhoa,
            string loaiTim,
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
                    dal.LayNhaCungCap();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimKiemNhaCungCap(
                    tuKhoa,
                    loaiTim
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