using System.Data.SqlClient;

namespace QuanLySieuThi.DAL
{
    public class DBConnection
    {
        protected SqlConnection conn =
            new SqlConnection(
                @"Data Source=LAPTOP-EPRO4T5J;
                Initial Catalog=DoAn1_HoangTienDung_QuanLySieuThiMini;
                Integrated Security=True");
    }
}