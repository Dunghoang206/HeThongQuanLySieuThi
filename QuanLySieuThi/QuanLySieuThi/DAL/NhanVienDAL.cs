using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class NhanVienDAL : DBConnection
    {
        // ================= LOAD =================

        public DataTable LayNhanVien()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_LayNhanVien",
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

        public int ThemNhanVien(
            NhanVienDTO nv
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_ThemNhanVien",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
            cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
            cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
            cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
            cmd.Parameters.AddWithValue("@SDT", nv.SDT);
            cmd.Parameters.AddWithValue("@Email", nv.Email);
            cmd.Parameters.AddWithValue("@Luong", nv.Luong);

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================

        public int SuaNhanVien(
            NhanVienDTO nv
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_SuaNhanVien",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
            cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
            cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
            cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
            cmd.Parameters.AddWithValue("@SDT", nv.SDT);
            cmd.Parameters.AddWithValue("@Email", nv.Email);
            cmd.Parameters.AddWithValue("@Luong", nv.Luong);

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XÓA =================

        public int XoaNhanVien(
            string maNV
        )
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_XoaNhanVien",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@MaNV",
                maNV
            );

            int kq =
                cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================

        public DataTable TimNhanVien(
            string tuKhoa
        )
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_TimNhanVien",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            da.SelectCommand.Parameters
                .AddWithValue(
                    "@MaNV",
                    tuKhoa
                );

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}