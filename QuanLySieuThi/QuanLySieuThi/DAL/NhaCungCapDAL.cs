using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class NhaCungCapDAL :
        DBConnection
    {
        public DataTable LayNhaCungCap()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LayNhaCungCap",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }

        public int ThemNhaCungCap(
            NhaCungCapDTO ncc
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemNhaCungCap",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaNCC",
                ncc.MaNCC
            );

            cmd.Parameters.AddWithValue(
                "@TenNCC",
                ncc.TenNCC
            );

            cmd.Parameters.AddWithValue(
                "@DiaChi",
                ncc.DiaChi
            );

            cmd.Parameters.AddWithValue(
                "@SDT",
                ncc.SDT
            );

            cmd.Parameters.AddWithValue(
                "@Email",
                ncc.Email
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        public int SuaNhaCungCap(
            NhaCungCapDTO ncc
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaNhaCungCap",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaNCC",
                ncc.MaNCC
            );

            cmd.Parameters.AddWithValue(
                "@TenNCC",
                ncc.TenNCC
            );

            cmd.Parameters.AddWithValue(
                "@DiaChi",
                ncc.DiaChi
            );

            cmd.Parameters.AddWithValue(
                "@SDT",
                ncc.SDT
            );

            cmd.Parameters.AddWithValue(
                "@Email",
                ncc.Email
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        public int XoaNhaCungCap(
            string maNCC
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaNhaCungCap",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaNCC",
                maNCC
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        public DataTable TimKiemNhaCungCap(
            string tuKhoa,
            string loaiTim
        )
        {
            SqlCommand cmd =
                new SqlCommand(
                    "sp_TimKiemNhaCungCap",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TuKhoa",
                tuKhoa
            );

            cmd.Parameters.AddWithValue(
                "@LoaiTim",
                loaiTim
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