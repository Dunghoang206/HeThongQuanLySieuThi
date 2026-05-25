using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLySieuThi.DAL
{
    public class BaoCaoDAL : DBConnection
    {
        // ================= ĐẾM HÓA ĐƠN =================

        public string DemHoaDon()
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_DemHoaDon",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            object kq =
                cmd.ExecuteScalar();

            conn.Close();

            return
                kq.ToString();
        }

        // ================= TỔNG DOANH THU =================

        public string TongDoanhThu()
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_TongDoanhThu",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            object kq =
                cmd.ExecuteScalar();

            conn.Close();

            return
                Convert.ToDouble(kq)
                .ToString("N0")
                + " VNĐ";
        }

        // ================= LOẠI BÁN CHẠY =================

        public string LoaiBanChay()
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_LoaiSanPhamBanChayNhat",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            SqlDataReader rd =
                cmd.ExecuteReader();

            string tenLoai = "";

            if (rd.Read())
            {
                tenLoai =
                    rd["TenLoai"]
                    .ToString();
            }

            conn.Close();

            return tenLoai;
        }

        // ================= LOẠI BÁN ÍT =================

        public string LoaiBanIt()
        {
            conn.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_LoaiSanPhamBanItNhat",
                    conn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            SqlDataReader rd =
                cmd.ExecuteReader();

            string tenLoai = "";

            if (rd.Read())
            {
                tenLoai =
                    rd["TenLoai"]
                    .ToString();
            }

            conn.Close();

            return tenLoai;
        }

        // ================= DOANH THU THEO THÁNG =================

        public DataTable DoanhThuTheoThang()
        {
            SqlDataAdapter da =
                new SqlDataAdapter(
                    "sp_DoanhThuTheoThang",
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