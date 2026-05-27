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
                drv_HoaDon.DataSource = bll.LayHoaDon();
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể tải dữ liệu hóa đơn từ hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        private void QuanLyHoaDon_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        // ================= THÊM =================
        private void btn_ThemHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                HoaDonDTO hd = new HoaDonDTO()
                {
                    MaHD = txt_MaHD.Text,
                    MaNV = txt_MaNV.Text,
                    MaKH = txt_MaKH.Text,
                    NgayLap = DateTime.TryParse(txt_NgayLap.Text, out DateTime dt) ? dt : DateTime.MinValue,
                    MaKM = txt_MaKM.Text
                };

                MessageBox.Show(bll.ThemHoaDon(hd));
                LoadHoaDon();
                ClearData();
            }
            catch (Exception)
            {
                MessageBox.Show("Thêm hóa đơn thất bại! Vui lòng kiểm tra lại thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= SỬA =================
        private void btn_SuaHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                HoaDonDTO hd = new HoaDonDTO()
                {
                    MaHD = txt_MaHD.Text,
                    MaNV = txt_MaNV.Text,
                    MaKH = txt_MaKH.Text,
                    NgayLap = DateTime.TryParse(txt_NgayLap.Text, out DateTime dt) ? dt : DateTime.MinValue,
                    MaKM = txt_MaKM.Text
                };

                MessageBox.Show(bll.SuaHoaDon(hd));
                LoadHoaDon();
                ClearData();
            }
            catch (Exception)
            {
                MessageBox.Show("Cập nhật thông tin hóa đơn thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= XÓA =================
        private void btn_XoaHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                HoaDonDTO hd = new HoaDonDTO()
                {
                    MaHD = txt_MaHD.Text,
                    MaNV = txt_MaNV.Text,
                    MaKH = txt_MaKH.Text,
                    NgayLap = DateTime.TryParse(txt_NgayLap.Text, out DateTime dt) ? dt : DateTime.MinValue,
                    MaKM = txt_MaKM.Text
                };

                MessageBox.Show(bll.XoaHoaDon(hd));
                LoadHoaDon();
                ClearData();
            }
            catch (Exception)
            {
                MessageBox.Show("Xóa hóa đơn thất bại! Hóa đơn này có thể đang chứa sản phẩm chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= TÌM KIẾM =================
        private void btn_TimKiemHoaDon_Click(object sender, EventArgs e)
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

                DataTable dt = new DataTable();
                MessageBox.Show(bll.TimKiemHoaDon(tuKhoa, ref dt));

                drv_HoaDon.DataSource = dt;
            }
            catch (Exception)
            {
                MessageBox.Show("Quá trình tìm kiếm gặp lỗi hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= CLICK DATAGRIDVIEW =================
        private void drv_HoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = drv_HoaDon.Rows[e.RowIndex];

                txt_MaHD.Text = row.Cells["MaHD"].Value.ToString();
                txt_MaNV.Text = row.Cells["MaNV"].Value.ToString();
                txt_MaKH.Text = row.Cells["MaKH"].Value.ToString();
                txt_NgayLap.Text = Convert.ToDateTime(row.Cells["NgayLap"].Value).ToString("yyyy-MM-dd");
                txt_MaKM.Text = row.Cells["MaKM"].Value.ToString();
                txt_TongTien.Text = row.Cells["TongTien"].Value.ToString();
            }
        }

        // ================= FORM CHI TIẾT =================
        private void btn_FormChiTietHoaDon_Click(object sender, EventArgs e)
        {
            QuanLyChiTietHoaDon f = new QuanLyChiTietHoaDon();
            f.Show();
        }
    }
}