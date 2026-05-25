using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class ChiTietPhieuNhapBLL
    {
        ChiTietPhieuNhapDAL dal =
            new ChiTietPhieuNhapDAL();

        // ================= LOAD =================

        public DataTable Lay()
        {
            return dal.LayChiTiet();
        }

        // ================= THÊM =================

        public string Them(
            ChiTietPhieuNhapDTO ct
        )
        {
            int kq = dal.Them(ct);

            if (kq > 0)
            {
                return "Thêm thành công";
            }

            return "Thêm thất bại";
        }

        // ================= SỬA =================

        public string Sua(
            ChiTietPhieuNhapDTO ct
        )
        {
            int kq = dal.Sua(ct);

            if (kq > 0)
            {
                return "Sửa thành công";
            }

            return "Sửa thất bại";
        }

        // ================= XÓA =================

        public string Xoa(
            string maCTPN
        )
        {
            int kq = dal.Xoa(maCTPN);

            if (kq > 0)
            {
                return "Xóa thành công";
            }

            return "Xóa thất bại";
        }

        // ================= TÌM KIẾM =================

        public string TimKiem(
            string maCTPN,
            out DataTable dt
        )
        {
            dt = dal.TimKiem(maCTPN);

            if (dt.Rows.Count > 0)
            {
                return "Tìm kiếm thành công";
            }

            return "Không tìm thấy dữ liệu";
        }
    }
}