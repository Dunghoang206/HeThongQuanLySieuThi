using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class SanPhamDAL : DBConnection
    {
        // ================= LẤY SẢN PHẨM =================
        public DataTable LaySanPham()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LaySanPham",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }

        // ================= LẤY LOẠI =================
        public DataTable LayLoaiSanPham()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LayLoaiSanPham",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }

        // ================= THÊM =================
        public int ThemSanPham(
            SanPhamDTO sp
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemSanPham",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaSP",
                sp.MaSP
            );

            cmd.Parameters.AddWithValue(
                "@MaNCC",
                sp.MaNCC
            );

            cmd.Parameters.AddWithValue(
                "@MaLoai",
                sp.MaLoai
            );

            cmd.Parameters.AddWithValue(
                "@TenSP",
                sp.TenSP
            );

            cmd.Parameters.AddWithValue(
                "@SoLuong",
                sp.SoLuong
            );

            cmd.Parameters.AddWithValue(
                "@NgaySX",
                sp.NgaySX
            );

            cmd.Parameters.AddWithValue(
                "@NgayHH",
                sp.NgayHH
            );

            cmd.Parameters.AddWithValue(
                "@GiaNhap",
                sp.GiaNhap
            );

            cmd.Parameters.AddWithValue(
                "@GiaBan",
                sp.GiaBan
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================
        public int SuaSanPham(
            SanPhamDTO sp
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaSanPham",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaSP",
                sp.MaSP
            );

            cmd.Parameters.AddWithValue(
                "@MaNCC",
                sp.MaNCC
            );

            cmd.Parameters.AddWithValue(
                "@MaLoai",
                sp.MaLoai
            );

            cmd.Parameters.AddWithValue(
                "@TenSP",
                sp.TenSP
            );

            cmd.Parameters.AddWithValue(
                "@SoLuong",
                sp.SoLuong
            );

            cmd.Parameters.AddWithValue(
                "@NgaySX",
                sp.NgaySX
            );

            cmd.Parameters.AddWithValue(
                "@NgayHH",
                sp.NgayHH
            );

            cmd.Parameters.AddWithValue(
                "@GiaNhap",
                sp.GiaNhap
            );

            cmd.Parameters.AddWithValue(
                "@GiaBan",
                sp.GiaBan
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XÓA =================
        public int XoaSanPham(
            string maSP
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaSanPham",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaSP",
                maSP
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================
        public DataTable TimSanPham(
            string tuKhoa
        )
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_TimSanPham",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters
                .AddWithValue(
                    "@TuKhoa",
                    tuKhoa
                );

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}