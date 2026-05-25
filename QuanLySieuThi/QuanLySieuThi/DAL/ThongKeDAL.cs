using System.Data;
using System.Data.SqlClient;

namespace QuanLySieuThi.DAL
{
    public class ThongKeDAL : DBConnection
    {
        // ================= THỐNG KÊ LOẠI SẢN PHẨM =================

        public DataTable ThongKeLoaiSanPham()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_ThongKeDoanhThuTheoLoaiSP",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }

        // ================= THỐNG KÊ DOANH THU NĂM =================

        public DataTable ThongKeDoanhThuNam()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_ThongKeDoanhThuTheoThang",
                    conn
                );

            da.SelectCommand.CommandType =
                CommandType.StoredProcedure;

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            return dt;
        }
    }
}