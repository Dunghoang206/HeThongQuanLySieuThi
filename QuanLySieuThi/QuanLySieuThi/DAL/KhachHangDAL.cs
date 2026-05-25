using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class KhachHangDAL : DBConnection
    {
        // ================= LOAD =================
        public DataTable LayKhachHang()
        {
            SqlCommand cmd =
                new SqlCommand(
                    "sp_LayKhachHang",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }

        // ================= THÊM =================
        public int ThemKhachHang(
            KhachHangDTO kh
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemKhachHang",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaKH",
                kh.MaKH
            );

            cmd.Parameters.AddWithValue(
                "@TenKH",
                kh.TenKH
            );

            cmd.Parameters.AddWithValue(
                "@GioiTinh",
                kh.GioiTinh
            );

            cmd.Parameters.AddWithValue(
                "@SDT",
                kh.SDT
            );

            cmd.Parameters.AddWithValue(
                "@DiaChi",
                kh.DiaChi
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================
        public int SuaKhachHang(
            KhachHangDTO kh
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaKhachHang",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaKH",
                kh.MaKH
            );

            cmd.Parameters.AddWithValue(
                "@TenKH",
                kh.TenKH
            );

            cmd.Parameters.AddWithValue(
                "@GioiTinh",
                kh.GioiTinh
            );

            cmd.Parameters.AddWithValue(
                "@SDT",
                kh.SDT
            );

            cmd.Parameters.AddWithValue(
                "@DiaChi",
                kh.DiaChi
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XOÁ =================
        public int XoaKhachHang(
            string maKH
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaKhachHang",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaKH",
                maKH
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================
        public DataTable TimKiemKhachHang(
            string tuKhoa
        )
        {
            SqlCommand cmd =
                new SqlCommand(
                    "sp_TimKiemKhachHang",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TuKhoa",
                tuKhoa
            );

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}