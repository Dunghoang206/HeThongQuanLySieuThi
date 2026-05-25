using System;

namespace QuanLySieuThi.DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; }

        public string MaNCC { get; set; }

        public string MaLoai { get; set; }

        public string TenSP { get; set; }

        public int SoLuong { get; set; }

        public DateTime NgaySX { get; set; }

        public DateTime NgayHH { get; set; }

        public double GiaNhap { get; set; }

        public double GiaBan { get; set; }
    }
}