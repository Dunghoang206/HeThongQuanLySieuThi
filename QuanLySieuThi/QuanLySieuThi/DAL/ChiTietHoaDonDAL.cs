using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class ChiTietHoaDonDAL : DBConnection
    {
        // ================= LẤY DANH SÁCH =================
        public DataTable LayChiTietHoaDon()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LayChiTietHoaDon",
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
        public int ThemChiTietHoaDon(
            ChiTietHoaDonDTO ct
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemChiTietHoaDon",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaCTHD",
                ct.MaCTHD
            );

            cmd.Parameters.AddWithValue(
                "@MaHD",
                ct.MaHD
            );

            cmd.Parameters.AddWithValue(
                "@MaSP",
                ct.MaSP
            );

            cmd.Parameters.AddWithValue(
                "@SoLuong",
                ct.SoLuong
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================
        public int SuaChiTietHoaDon(
            ChiTietHoaDonDTO ct
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaChiTietHoaDon",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaCTHD",
                ct.MaCTHD
            );

            cmd.Parameters.AddWithValue(
                "@MaSP",
                ct.MaSP
            );

            cmd.Parameters.AddWithValue(
                "@SoLuong",
                ct.SoLuong
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XÓA =================
        public int XoaChiTietHoaDon(
            string maCTHD
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaChiTietHoaDon",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaCTHD",
                maCTHD
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================
        public DataTable TimChiTietHoaDon(
            string tuKhoa
        )
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_TimChiTietHoaDon",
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