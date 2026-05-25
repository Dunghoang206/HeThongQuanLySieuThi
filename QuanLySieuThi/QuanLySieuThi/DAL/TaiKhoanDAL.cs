using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class TaiKhoanDAL : DBConnection
    {
        // ================= LOAD =================

        public DataTable LayTaiKhoan()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LayTaiKhoan",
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

        public int ThemTaiKhoan(
            TaiKhoanDTO tk
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemTaiKhoan",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TenDangNhap",
                tk.TenDangNhap
            );

            cmd.Parameters.AddWithValue(
                "@MatKhau",
                tk.MatKhau
            );

            cmd.Parameters.AddWithValue(
                "@MaNV",
                tk.MaNV
            );

            cmd.Parameters.AddWithValue(
                "@Quyen",
                tk.Quyen
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================

        public int SuaTaiKhoan(
            TaiKhoanDTO tk
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaTaiKhoan",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TenDangNhap",
                tk.TenDangNhap
            );

            cmd.Parameters.AddWithValue(
                "@MatKhau",
                tk.MatKhau
            );

            cmd.Parameters.AddWithValue(
                "@Quyen",
                tk.Quyen
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XÓA =================

        public int XoaTaiKhoan(
            string tenDangNhap
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaTaiKhoan",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TenDangNhap",
                tenDangNhap
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================

        public DataTable TimKiemTaiKhoan(
            string tuKhoa
        )
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_TimKiemTaiKhoan",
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