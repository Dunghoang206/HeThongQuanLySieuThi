using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyPhieuNhap : Form
    {
        PhieuNhapBLL bll = new PhieuNhapBLL();

        public QuanLyPhieuNhap()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            dgv_PhieuNhap.DataSource = bll.Lay();
        }

        private void QuanLyPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= THÊM =================
        private void btn_ThemPhieuNhap_Click(object sender, EventArgs e)
        {
            PhieuNhapDTO pn = new PhieuNhapDTO()
            {
                MaPN = txt_MaPN.Text,
                MaNV = txt_MaNV.Text,
                MaNCC = txt_MaNCC.Text,
                NgayNhap = DateTime.Parse(txt_NgayNhap.Text),
            };

            MessageBox.Show(bll.Them(pn));
            LoadData();
        }

        // ================= SỬA =================
        private void btn_SuaPhieuNhap_Click(object sender, EventArgs e)
        {
            PhieuNhapDTO pn = new PhieuNhapDTO()
            {
                MaPN = txt_MaPN.Text,
                MaNV = txt_MaNV.Text,
                MaNCC = txt_MaNCC.Text,
                NgayNhap = DateTime.Parse(txt_NgayNhap.Text),
            };

            MessageBox.Show(bll.Sua(pn));
            LoadData();
        }

        // ================= XOÁ =================
        private void btn_XoaPhieuNhap_Click(object sender, EventArgs e)
        {
            MessageBox.Show(bll.Xoa(txt_MaPN.Text));
            LoadData();
        }

        // ================= TÌM KIẾM =================
        private void btn_TimKiemPhieuNhap_Click(object sender, EventArgs e)
        {
            dgv_PhieuNhap.DataSource = bll.TimKiem(txt_MaPN.Text);
        }

        // ================= MỞ FORM CHI TIẾT =================
        private void btn_FormChiTietPhieuNhap_Click(object sender, EventArgs e)
        {
            QuanLyChiTietPhieuNhap f = new QuanLyChiTietPhieuNhap();
            f.Show();
        }

        // ================= CLICK GRID =================
        private void dgv_PhieuNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_PhieuNhap.Rows[e.RowIndex];

                txt_MaPN.Text = row.Cells["MaPN"].Value.ToString();
                txt_MaNV.Text = row.Cells["MaNV"].Value.ToString();
                txt_MaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                txt_NgayNhap.Text = row.Cells["NgayNhap"].Value.ToString();
                txt_TongTien.Text = row.Cells["TongTien"].Value.ToString();
            }
        }
    }
}