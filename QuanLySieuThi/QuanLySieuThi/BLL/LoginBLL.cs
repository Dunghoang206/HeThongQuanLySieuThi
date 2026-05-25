using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class LoginBLL
    {
        LoginDAL dal = new LoginDAL();

        public LoginDTO DangNhap(LoginDTO login)
        {
            if (
                login.TenDangNhap == "" ||
                login.MatKhau == ""
               )
            {
                return null;
            }

            return dal.DangNhap(login);
        }
    }
} 