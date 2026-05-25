using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class LoaiSanPhamBLL
    {
        LoaiSanPhamDAL dal =
            new LoaiSanPhamDAL();

        // ================= LOAD =================

        public DataTable Lay()
        {
            return dal.LayLoaiSanPham();
        }

        // ================= THÊM =================

        public string Them(
            LoaiSanPhamDTO loai
        )
        {
            if (
                string.IsNullOrEmpty(
                    loai.MaLoai
                )
               )
            {
                return
                    "Thiếu mã loại";
            }

            if (
                string.IsNullOrEmpty(
                    loai.TenLoai
                )
               )
            {
                return
                    "Thiếu tên loại";
            }

            int kq =
                dal.ThemLoaiSanPham(
                    loai
                );

            return kq > 0
                ? "Thêm thành công"
                : "Thêm thất bại";
        }

        // ================= SỬA =================

        public string Sua(
            LoaiSanPhamDTO loai
        )
        {
            if (
                string.IsNullOrEmpty(
                    loai.MaLoai
                )
               )
            {
                return
                    "Chưa chọn loại sản phẩm";
            }

            int kq =
                dal.SuaLoaiSanPham(
                    loai
                );

            return kq > 0
                ? "Sửa thành công"
                : "Sửa thất bại";
        }

        // ================= XÓA =================

        public string Xoa(
            string maLoai
        )
        {
            if (
                string.IsNullOrEmpty(
                    maLoai
                )
               )
            {
                return
                    "Chưa chọn mã loại";
            }

            int kq =
                dal.XoaLoaiSanPham(
                    maLoai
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
                    dal.LayLoaiSanPham();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            if (tuKhoa.Length < 2)
            {
                dt =
                    dal.LayLoaiSanPham();

                return
                    "Vui lòng nhập ít nhất 2 ký tự";
            }

            dt =
                dal.TimKiemLoaiSanPham(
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