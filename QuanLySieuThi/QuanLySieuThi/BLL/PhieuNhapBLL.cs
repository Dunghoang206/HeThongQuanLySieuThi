using System.Data;
using System;
using System.Windows.Forms;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class PhieuNhapBLL
    {
        PhieuNhapDAL dal = new PhieuNhapDAL();

        public DataTable Lay()
        {
            return dal.LayPhieuNhap();
        }

        public string Them(PhieuNhapDTO pn)
        {
            if (string.IsNullOrEmpty(pn.MaPN))
                return "Thiếu mã phiếu nhập";

            if (string.IsNullOrEmpty(pn.MaNV))
                return "Thiếu mã nhân viên";

            if (string.IsNullOrEmpty(pn.MaNCC))
                return "Thiếu mã nhà cung cấp";

            if (pn.NgayNhap == DateTime.MinValue)
                return "Thiếu ngày nhập";
            int kq = dal.Them(pn);

            return kq > 0 ? "Thêm thành công" : "Thêm thất bại";
        }

        public string Sua(PhieuNhapDTO pn)
        {
            if (string.IsNullOrEmpty(pn.MaPN))
                return "Thiếu mã phiếu nhập";

            int kq = dal.Sua(pn);

            return kq > 0 ? "Sửa thành công" : "Sửa thất bại";
        }

        public string Xoa(string maPN)
        {
            if (string.IsNullOrEmpty(maPN))
                return "Chưa chọn mã";

            int kq = dal.Xoa(maPN);

            return kq > 0 ? "Xóa thành công" : "Xóa thất bại";
        }

        public DataTable TimKiem(string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
                return dal.LayPhieuNhap();
            return dal.TimKiem(tuKhoa);

        }
    }
}