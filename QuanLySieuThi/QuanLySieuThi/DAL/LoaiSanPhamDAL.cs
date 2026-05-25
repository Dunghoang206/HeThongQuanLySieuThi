using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class LoaiSanPhamDAL : DBConnection
    {
        // ================= LẤY =================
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
        public int ThemLoaiSanPham(
            LoaiSanPhamDTO loai
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemLoaiSanPham",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaLoai",
                loai.MaLoai
            );

            cmd.Parameters.AddWithValue(
                "@TenLoai",
                loai.TenLoai
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================
        public int SuaLoaiSanPham(
            LoaiSanPhamDTO loai
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaLoaiSanPham",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaLoai",
                loai.MaLoai
            );

            cmd.Parameters.AddWithValue(
                "@TenLoai",
                loai.TenLoai
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XÓA =================
        public int XoaLoaiSanPham(
            string maLoai
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaLoaiSanPham",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaLoai",
                maLoai
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================
        public DataTable TimKiemLoaiSanPham(
            string tuKhoa
        )
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_TimKiemLoaiSanPham",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue(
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
