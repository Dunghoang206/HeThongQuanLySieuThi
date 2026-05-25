using System.Data;
using System.Data.SqlClient;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.DAL
{
    public class LoginDAL : DBConnection
    {
        public LoginDTO DangNhap(LoginDTO login)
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

            LoginDTO tk = null;

            if (rd.Read())
            {
                tk = new LoginDTO();

                tk.TenDangNhap =
                    rd["TenDangNhap"].ToString();

                tk.TenNV =
                    rd["TenNV"].ToString();

                tk.Quyen =
                    rd["Quyen"].ToString();
            }

            conn.Close();

            return tk;
        }
    }
}