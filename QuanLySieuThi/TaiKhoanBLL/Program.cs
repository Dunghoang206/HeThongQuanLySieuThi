using QuanLySieuThi.DAL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi.BLL
{
    public class TaiKhoanBLL
    {
        TaiKhoanDAL dal = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(
            string tk,
            string mk)
        {
            if (tk.Trim() == "" ||
                mk.Trim() == "")
            {
                return null;
            }

            return dal.DangNhap(tk, mk);
        }
    }
}