// ================= .CS =================

using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyChiTietHoaDon : Form
    {
        ChiTietHoaDonBLL bll =
            new ChiTietHoaDonBLL();

        public QuanLyChiTietHoaDon()
        {
            InitializeComponent();
        }

        // ================= LOAD =================

        void LoadData()
        {
            dgv_ChiTietHoaDon.DataSource =
                bll.Lay();
        }

        private void QuanLyChiTietHoaDon_Load(
            object sender,
            EventArgs e
        )
        {
            LoadData();
        }

        // ================= THÊM =================

        private void btn_ThemChiTietHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            ChiTietHoaDonDTO ct =
                new ChiTietHoaDonDTO()
                {
                    MaCTHD =
                        txt_MaCTHD.Text,

                    MaHD =
                        txt_MaHD.Text,

                    MaSP =
                        txt_MaSanPham.Text,

                    SoLuong =
                        int.Parse(
                            txt_SoLuong.Text
                        )
                };

            MessageBox.Show(
                bll.Them(ct)
            );

            LoadData();
        }

        // ================= SỬA =================

        private void btn_SuaChiTietHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            ChiTietHoaDonDTO ct =
                new ChiTietHoaDonDTO()
                {
                    MaCTHD =
                        txt_MaCTHD.Text,

                    MaSP =
                        txt_MaSanPham.Text,

                    SoLuong =
                        int.Parse(
                            txt_SoLuong.Text
                        )
                };

            MessageBox.Show(
                bll.Sua(ct)
            );

            LoadData();
        }

        // ================= XÓA =================

        private void btn_XoaChiTietHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            MessageBox.Show(
                bll.Xoa(
                    txt_MaCTHD.Text
                )
            );

            LoadData();
        }

        // ================= TÌM KIẾM =================

        private void btn_TimKiemChiTietHoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            DataTable dt;

            MessageBox.Show(
                bll.TimKiem(
                    txt_MaHD.Text,
                    out dt
                )
            );

            dgv_ChiTietHoaDon.DataSource =
                dt;
        }
        // ================= TẮT FORM =================
        private void btn_TatForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= CLICK GRID =================

        private void dgv_ChiTietHoaDon_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_ChiTietHoaDon.Rows[
                        e.RowIndex
                    ];

                txt_MaCTHD.Text =
                    row.Cells["MaCTHD"]
                    .Value.ToString();

                txt_MaHD.Text =
                    row.Cells["MaHD"]
                    .Value.ToString();

                txt_MaSanPham.Text =
                    row.Cells["MaSP"]
                    .Value.ToString();

                txt_SoLuong.Text =
                    row.Cells["SoLuong"]
                    .Value.ToString();

                txt_Gia.Text =
                    row.Cells["DonGia"]
                    .Value.ToString();

                txt_TongTien.Text =
                    row.Cells["ThanhTien"]
                    .Value.ToString();
            }
        }
    }
}