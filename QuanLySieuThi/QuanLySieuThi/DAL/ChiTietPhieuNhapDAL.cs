using System;
using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class ChiTietPhieuNhapDAL : DBConnection
    {
        // ================= LOAD =================
        public DataTable LayChiTiet()
        {
            SqlCommand cmd =
                new SqlCommand("sp_LayChiTietPhieuNhap", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }

        // ================= THÊM =================
        public int Them(ChiTietPhieuNhapDTO ct)
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand("sp_ThemChiTietPhieuNhap", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaCTPN", ct.MaCTPN);
            cmd.Parameters.AddWithValue("@MaPN", ct.MaPN);
            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);

            int kq = cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= SỬA =================
        public int Sua(ChiTietPhieuNhapDTO ct)
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand("sp_SuaChiTietPhieuNhap", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaCTPN", ct.MaCTPN);
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
            cmd.Parameters.AddWithValue("@MaPN", ct.MaPN);
            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
            int kq = cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= XOÁ =================
        public int Xoa(string maCTPN)
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand("sp_XoaChiTietPhieuNhap", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaCTPN", maCTPN);

            int kq = cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }

        // ================= TÌM KIẾM =================
        public DataTable TimKiem(string maCTPN)
        {
            SqlCommand cmd =
                new SqlCommand("sp_TimChiTietPhieuNhap", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaCTPN", maCTPN);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}