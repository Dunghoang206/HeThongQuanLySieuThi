using System;
using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class PhieuNhapDAL : DBConnection
    {
        public DataTable LayPhieuNhap()
        {
            SqlCommand cmd = new SqlCommand("sp_LayPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public int Them(PhieuNhapDTO pn)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("sp_ThemPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaPN", pn.MaPN);
            cmd.Parameters.AddWithValue("@MaNV", pn.MaNV);
            cmd.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
            cmd.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);

            int kq = cmd.ExecuteNonQuery();
            conn.Close();

            return kq;
        }

        public int Sua(PhieuNhapDTO pn)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("sp_SuaPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaPN", pn.MaPN);
            cmd.Parameters.AddWithValue("@MaNV", pn.MaNV);
            cmd.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
            cmd.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);

            int kq = cmd.ExecuteNonQuery();
            conn.Close();

            return kq;
        }

        public int Xoa(string maPN)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("sp_XoaPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaPN", maPN);

            int kq = cmd.ExecuteNonQuery();
            conn.Close();

            return kq;
        }

        public DataTable TimKiem(string tuKhoa)
        {
            SqlCommand cmd = new SqlCommand("sp_TimKiemPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }
}