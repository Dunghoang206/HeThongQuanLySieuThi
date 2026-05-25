using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class SanPhamBLL
    {
        SanPhamDAL dal =
            new SanPhamDAL();

        // ================= LOAD =================

        public DataTable Lay()
        {
            return dal.LaySanPham();
        }

        public DataTable LayLoai()
        {
            return dal.LayLoaiSanPham();
        }

        // ================= THÊM =================

        public string Them(
            SanPhamDTO sp
        )
        {
            if (
                string.IsNullOrEmpty(
                    sp.MaSP
                )
               )
            {
                return
                    "Thiếu mã sản phẩm";
            }

            if (
                string.IsNullOrEmpty(
                    sp.TenSP
                )
               )
            {
                return
                    "Thiếu tên sản phẩm";
            }

            if (sp.SoLuong < 0)
            {
                return
                    "Số lượng không hợp lệ";
            }

            if (sp.GiaNhap < 0)
            {
                return
                    "Giá nhập không hợp lệ";
            }

            if (sp.GiaBan < 0)
            {
                return
                    "Giá bán không hợp lệ";
            }

            int kq =
                dal.ThemSanPham(sp);

            return kq > 0
                ? "Thêm sản phẩm thành công"
                : "Thêm sản phẩm thất bại";
        }

        // ================= SỬA =================

        public string Sua(
            SanPhamDTO sp
        )
        {
            if (
                string.IsNullOrEmpty(
                    sp.MaSP
                )
               )
            {
                return
                    "Chưa chọn sản phẩm";
            }

            int kq =
                dal.SuaSanPham(sp);

            return kq > 0
                ? "Sửa sản phẩm thành công"
                : "Sửa sản phẩm thất bại";
        }

        // ================= XÓA =================

        public string Xoa(
            string maSP
        )
        {
            if (
                string.IsNullOrEmpty(
                    maSP
                )
               )
            {
                return
                    "Chưa chọn sản phẩm";
            }

            int kq =
                dal.XoaSanPham(maSP);

            return kq > 0
                ? "Xóa sản phẩm thành công"
                : "Xóa sản phẩm thất bại";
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
                    dal.LaySanPham();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimSanPham(
                    tuKhoa
                );

            if (dt.Rows.Count > 0)
            {
                return
                    "Tìm kiếm thành công";
            }

            return
                "Không tìm thấy sản phẩm";
        }
    }
}