using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyKhachHang : Form
    {
        KhachHangBLL bll =
            new KhachHangBLL();

        public QuanLyKhachHang()
        {
            InitializeComponent();
        }

        // ================= LOAD =================
        void LoadData()
        {
            dgv_KhachHang.DataSource =
                bll.Lay();
        }

        private void QuanLyKhachHang_Load(
            object sender,
            EventArgs e
        )
        {
            LoadData();
        }

        // ================= THÊM =================
        private void btn_ThemKhachHang_Click(
            object sender,
            EventArgs e
        )
        {
            KhachHangDTO kh =
                new KhachHangDTO()
                {
                    MaKH = txt_MaKH.Text,
                    TenKH = txt_TenKH.Text,
                    GioiTinh =
                        txt_GioiTinhKH.Text,
                    SDT = txt_SDTKH.Text,
                    DiaChi =
                        txt_DiaChiKH.Text
                };

            MessageBox.Show(
                bll.Them(kh)
            );

            LoadData();
        }

        // ================= SỬA =================
        private void btn_SuaKhachHang_Click(
            object sender,
            EventArgs e
        )
        {
            KhachHangDTO kh =
                new KhachHangDTO()
                {
                    MaKH = txt_MaKH.Text,
                    TenKH = txt_TenKH.Text,
                    GioiTinh =
                        txt_GioiTinhKH.Text,
                    SDT = txt_SDTKH.Text,
                    DiaChi =
                        txt_DiaChiKH.Text
                };

            MessageBox.Show(
                bll.Sua(kh)
            );

            LoadData();
        }

        // ================= XOÁ =================
        private void btn_XoaKhachHang_Click(
            object sender,
            EventArgs e
        )
        {
            MessageBox.Show(
                bll.Xoa(
                    txt_MaKH.Text
                )
            );

            LoadData();
        }

        // ================= TÌM KIẾM =================
        private void btn_TimKiemKhachHang_Click(
            object sender,
            EventArgs e
)
        {
            DataTable dt;

            string tb =
                bll.TimKiem(
                    txt_MaKH.Text,
                    out dt
                );

            dgv_KhachHang.DataSource =
                dt;

            MessageBox.Show(tb);
        }

        // ================= CLICK GRID =================
        private void dgv_KhachHang_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_KhachHang.Rows[
                        e.RowIndex
                    ];

                txt_MaKH.Text =
                    row.Cells["MaKH"]
                    .Value.ToString();

                txt_TenKH.Text =
                    row.Cells["TenKH"]
                    .Value.ToString();

                txt_GioiTinhKH.Text =
                    row.Cells["GioiTinh"]
                    .Value.ToString();

                txt_SDTKH.Text =
                    row.Cells["SDT"]
                    .Value.ToString();

                txt_DiaChiKH.Text =
                    row.Cells["DiaChi"]
                    .Value.ToString();
            }
        }
    }
}