using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyKhachHang : Form
    {
        KhachHangBLL bll = new KhachHangBLL();

        public QuanLyKhachHang()
        {
            InitializeComponent();
        }

        // ================= LOAD =================
        void LoadData()
        {
            try
            {
                dgv_KhachHang.DataSource = bll.Lay();
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể tải dữ liệu khách hàng từ hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void QuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= THÊM =================
        private void btn_ThemKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                KhachHangDTO kh = new KhachHangDTO()
                {
                    MaKH = txt_MaKH.Text,
                    TenKH = txt_TenKH.Text,
                    GioiTinh = txt_GioiTinhKH.Text,
                    SDT = txt_SDTKH.Text,
                    DiaChi = txt_DiaChiKH.Text
                };

                MessageBox.Show(bll.Them(kh));
                LoadData();
            }
            catch (Exception)
            {
                MessageBox.Show("Thêm khách hàng thất bại! Vui lòng kiểm tra lại thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= SỬA =================
        private void btn_SuaKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                KhachHangDTO kh = new KhachHangDTO()
                {
                    MaKH = txt_MaKH.Text,
                    TenKH = txt_TenKH.Text,
                    GioiTinh = txt_GioiTinhKH.Text,
                    SDT = txt_SDTKH.Text,
                    DiaChi = txt_DiaChiKH.Text
                };

                MessageBox.Show(bll.Sua(kh));
                LoadData();
            }
            catch (Exception)
            {
                MessageBox.Show("Cập nhật thông tin khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= XOÁ =================
        private void btn_XoaKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                KhachHangDTO kh = new KhachHangDTO()
                {
                    MaKH = txt_MaKH.Text,
                    TenKH = txt_TenKH.Text,
                    GioiTinh = txt_GioiTinhKH.Text,
                    SDT = txt_SDTKH.Text,
                    DiaChi = txt_DiaChiKH.Text
                };

                MessageBox.Show(bll.Xoa(kh));
                LoadData();
            }
            catch (Exception)
            {
                MessageBox.Show("Xóa khách hàng thất bại! Khách hàng này có thể đã phát sinh lịch sử mua hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================= TÌM KIẾM =================
        private void btn_TimKiemKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt;
                string tb = bll.TimKiem(txt_MaKH.Text, out dt);

                dgv_KhachHang.DataSource = dt;
                MessageBox.Show(tb);
            }
            catch (Exception)
            {
                MessageBox.Show("Quá trình tìm kiếm gặp lỗi hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= CLICK GRID =================
        private void dgv_KhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_KhachHang.Rows[e.RowIndex];

                txt_MaKH.Text = row.Cells["MaKH"].Value.ToString();
                txt_TenKH.Text = row.Cells["TenKH"].Value.ToString();
                txt_GioiTinhKH.Text = row.Cells["GioiTinh"].Value.ToString();
                txt_SDTKH.Text = row.Cells["SDT"].Value.ToString();
                txt_DiaChiKH.Text = row.Cells["DiaChi"].Value.ToString();
            }
        }
    }
}