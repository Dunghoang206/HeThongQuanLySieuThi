using System;
using System.Data;
using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class HoaDonBLL
    {
        HoaDonDAL dal =
            new HoaDonDAL();

        // ================= LOAD =================
        public DataTable LayHoaDon()
        {
            return dal.LayHoaDon();
        }

        // ================= THÊM =================
        public string ThemHoaDon(HoaDonDTO hd)
        {
            if (string.IsNullOrWhiteSpace(hd.MaHD))
            {
                return
                    "Mã hóa đơn không được để trống";
            }

            if (hd.NgayLap == DateTime.MinValue)
            {
                return
                    "Ngày lập không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaNV))
            {
                return
                    "Mã nhân viên không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaKH))
            {
                return
                    "Mã khách hàng không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaKM))
            {
                return
                    "Mã khuyến mãi không được để trống";
            }

            bool kq = dal.ThemHoaDon(hd);

            if (kq)
            {
                return
                    "Thêm hóa đơn thành công";
            }

            return
                "Thêm hóa đơn thất bại";
        }

        // ================= SỬA =================
        public string SuaHoaDon(HoaDonDTO hd)
        {
            if (string.IsNullOrWhiteSpace(hd.MaHD))
            {
                return
                    "Chưa chọn mã hóa đơn";
            }

            if (hd.NgayLap == DateTime.MinValue)
            {
                return
                    "Ngày lập không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaNV))
            {
                return
                    "Mã nhân viên không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaKH))
            {
                return
                    "Mã khách hàng không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaKM))
            {
                return
                    "Mã khuyến mãi không được để trống";
            }

            bool kq = dal.SuaHoaDon(hd);

            if (kq)
            {
                return
                    "Sửa hóa đơn thành công";
            }

            return
                "Sửa hóa đơn thất bại";
        }

        // ================= XOÁ =================
        public string XoaHoaDon(HoaDonDTO hd)
        {
            if (string.IsNullOrWhiteSpace(hd.MaHD))
            {
                return
                    "Chưa chọn mã hóa đơn";
            }

            if (hd.NgayLap == DateTime.MinValue)
            {
                return
                    "Ngày lập không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaNV))
            {
                return
                    "Mã nhân viên không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaKH))
            {
                return
                    "Mã khách hàng không được để trống";
            }

            if (string.IsNullOrWhiteSpace(hd.MaKM))
            {
                return
                    "Mã khuyến mãi không được để trống";
            }

            bool kq = dal.XoaHoaDon(hd.MaHD);

            if (kq)
            {
                return
                    "Xóa hóa đơn thành công";
            }

            return
                "Xóa hóa đơn thất bại";
        }

        // ================= TÌM KIẾM =================
        public string TimKiemHoaDon(
            string tuKhoa,
            ref DataTable dt
        )
        {
            if (
                string.IsNullOrEmpty(
                    tuKhoa
                )
               )
            {
                dt = dal.LayHoaDon();

                return "Vui lòng nhập dữ liệu tìm kiếm";
            }

            dt =
                dal.TimKiemHoaDon(
                    tuKhoa
                );

            if (dt.Rows.Count > 0)
            {
                return "Tìm kiếm thành công";
            }

            return "Không tìm thấy dữ liệu";
        }
    }
}