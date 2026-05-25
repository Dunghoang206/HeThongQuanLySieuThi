using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class LoginDAL : DBConnection
    {
        public bool DangNhap(LoginDTO login)
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand("sp_DangNhap", conn);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TenDangNhap",
                login.TenDangNhap
            );

            cmd.Parameters.AddWithValue(
                "@MatKhau",
                login.MatKhau
            );

            SqlDataReader rd =
                cmd.ExecuteReader();

            bool ketQua = rd.Read();

            conn.Close();

            return ketQua;
        }
    }
}