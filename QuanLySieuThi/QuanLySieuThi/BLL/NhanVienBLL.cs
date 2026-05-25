using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class NhanVienBLL
    {
        NhanVienDAL dal =
            new NhanVienDAL();

        // ================= LOAD =================

        public DataTable LayNhanVien()
        {
            return dal.LayNhanVien();
        }

        // ================= THÊM =================

        public string ThemNhanVien(
            NhanVienDTO nv
        )
        {
            if (nv.MaNV == "")
                return "Chưa nhập mã nhân viên";

            if (nv.TenNV == "")
                return "Chưa nhập tên nhân viên";

            int kq =
                dal.ThemNhanVien(nv);

            return kq > 0
                ? "Thêm thành công"
                : "Thêm thất bại";
        }

        // ================= SỬA =================

        public string SuaNhanVien(
            NhanVienDTO nv
        )
        {
            if (nv.MaNV == "")
                return "Chưa chọn nhân viên";

            int kq =
                dal.SuaNhanVien(nv);

            return kq > 0
                ? "Sửa thành công"
                : "Sửa thất bại";
        }

        // ================= XÓA =================

        public string XoaNhanVien(
            string maNV
        )
        {
            if (maNV == "")
                return "Chưa chọn mã nhân viên";

            int kq =
                dal.XoaNhanVien(maNV);

            return kq > 0
                ? "Xóa thành công"
                : "Xóa thất bại";
        }

        // ================= TÌM KIẾM =================

        public string TimNhanVien(
            string tuKhoa,
            out DataTable dt
        )
        {
            if (string.IsNullOrEmpty(tuKhoa))
            {
                dt =
                    dal.LayNhanVien();

                return
                    "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimNhanVien(tuKhoa);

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