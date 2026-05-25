using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyHoaDon : Form
    {
        HoaDonBLL bll = new HoaDonBLL();

        public QuanLyHoaDon()
        {
            InitializeComponent();
        }

        // ================= LOAD =================
        void LoadHoaDon()
        {
            try
            {
                drv_HoaDon.DataSource =
                    bll.LayHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= CLEAR =================
        void ClearData()
        {
            txt_MaHD.Clear();
            txt_MaNV.Clear();
            txt_MaKH.Clear();
            txt_NgayLap.Clear();
            txt_MaKM.Clear();
            txt_TongTien.Clear();
        }

        // ================= LOAD FORM =================
        private void QuanLyHoaDon_Load(
            object sender,
            EventArgs e
        )
        {
            LoadHoaDon();
        }

        // ================= THÊM =================
        private void btn_ThemHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                HoaDonDTO hd =
                    new HoaDonDTO();

                hd.MaHD = txt_MaHD.Text;
                hd.MaNV = txt_MaNV.Text;
                hd.MaKH = txt_MaKH.Text;

                hd.NgayLap =
                    DateTime.Parse(
                        txt_NgayLap.Text
                    );

                hd.MaKM = txt_MaKM.Text;

                MessageBox.Show(
                    bll.ThemHoaDon(hd)
                );

                LoadHoaDon();

                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= SỬA =================
        private void btn_SuaHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                HoaDonDTO hd =
                    new HoaDonDTO();

                hd.MaHD = txt_MaHD.Text;
                hd.MaNV = txt_MaNV.Text;
                hd.MaKH = txt_MaKH.Text;

                hd.NgayLap =
                    DateTime.Parse(
                        txt_NgayLap.Text
                    );

                hd.MaKM = txt_MaKM.Text;

                MessageBox.Show(
                    bll.SuaHoaDon(hd)
                );

                LoadHoaDon();

                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= XÓA =================
        private void btn_XoaHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                MessageBox.Show(
                    bll.XoaHoaDon(
                        txt_MaHD.Text
                    )
                );

                LoadHoaDon();

                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= TÌM KIẾM =================
        private void btn_TimKiemHoaDon_Click(
    object sender,
    EventArgs e
)
        {
            try
            {
                string tuKhoa = "";

                if (!string.IsNullOrWhiteSpace(txt_MaHD.Text))
                    tuKhoa = txt_MaHD.Text.Trim();

                else if (!string.IsNullOrWhiteSpace(txt_MaNV.Text))
                    tuKhoa = txt_MaNV.Text.Trim();

                else if (!string.IsNullOrWhiteSpace(txt_MaKH.Text))
                    tuKhoa = txt_MaKH.Text.Trim();

                else if (!string.IsNullOrWhiteSpace(txt_MaKM.Text))
                    tuKhoa = txt_MaKM.Text.Trim();

                DataTable dt =
                    new DataTable();

                MessageBox.Show(
                    bll.TimKiemHoaDon(
                        tuKhoa,
                        ref dt
                    )
                );

                drv_HoaDon.DataSource =
                    dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= CLICK DATAGRIDVIEW =================
        private void drv_HoaDon_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    drv_HoaDon.Rows[e.RowIndex];

                txt_MaHD.Text =
                    row.Cells["MaHD"].Value.ToString();

                txt_MaNV.Text =
                    row.Cells["MaNV"].Value.ToString();

                txt_MaKH.Text =
                    row.Cells["MaKH"].Value.ToString();

                txt_NgayLap.Text =
                    Convert.ToDateTime(
                        row.Cells["NgayLap"].Value
                    ).ToString("yyyy-MM-dd");

                txt_MaKM.Text =
                    row.Cells["MaKM"].Value.ToString();

                txt_TongTien.Text =
                    row.Cells["TongTien"].Value.ToString();
            }
        }

        // ================= FORM CHI TIẾT =================
        private void btn_FormChiTietHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            QuanLyChiTietHoaDon f =
                new QuanLyChiTietHoaDon();

            f.Show();
        }

        // ================= EVENT RỖNG =================
        private void txt_MaHD_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void txt_MaNV_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void txt_MaKH_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void txt_NgayLap_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void txt_MaKM_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void txt_TongTien_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void grb_ThongTinHoaDon_Enter(
            object sender,
            EventArgs e
        )
        {

        }
    }
}