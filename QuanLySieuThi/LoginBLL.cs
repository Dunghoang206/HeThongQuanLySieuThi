using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class LoginBLL
    {
        LoginDAL dal = new LoginDAL();

        public bool DangNhap(LoginDTO login)
        {
            if (
                login.TenDangNhap == "" ||
                login.MatKhau == ""
               )
            {
                return false;
            }

            return dal.DangNhap(login);
        }
    }
}