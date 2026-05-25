using System;
using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class HoaDonDAL : DBConnection
    {
        // ================= LẤY DỮ LIỆU =================
        public DataTable LayHoaDon()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LayHoaDon",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }

        // ================= THÊM =================
        public bool ThemHoaDon(HoaDonDTO hd)
        {
            try
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        "sp_ThemHoaDon",
                        conn
                    );

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@MaHD",
                    hd.MaHD
                );

                cmd.Parameters.AddWithValue(
                    "@MaNV",
                    hd.MaNV
                );

                cmd.Parameters.AddWithValue(
                    "@MaKH",
                    hd.MaKH
                );

                cmd.Parameters.AddWithValue(
                    "@NgayLap",
                    hd.NgayLap
                );

                cmd.Parameters.AddWithValue(
                    "@MaKM",
                    hd.MaKM
                );

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        // ================= SỬA =================
        public bool SuaHoaDon(HoaDonDTO hd)
        {
            try
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        "sp_SuaHoaDon",
                        conn
                    );

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@MaHD",
                    hd.MaHD
                );

                cmd.Parameters.AddWithValue(
                    "@MaNV",
                    hd.MaNV
                );

                cmd.Parameters.AddWithValue(
                    "@MaKH",
                    hd.MaKH
                );

                cmd.Parameters.AddWithValue(
                    "@NgayLap",
                    hd.NgayLap
                );

                cmd.Parameters.AddWithValue(
                    "@MaKM",
                    hd.MaKM
                );

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        // ================= XOÁ =================
        public bool XoaHoaDon(string maHD)
        {
            try
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        "sp_XoaHoaDon",
                        conn
                    );

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@MaHD",
                    maHD
                );

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        // ================= TÌM KIẾM =================
        public DataTable TimKiemHoaDon(string tuKhoa)
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_TimKiemHoaDon",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue(
                "@TuKhoa",
                tuKhoa
            );

            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}