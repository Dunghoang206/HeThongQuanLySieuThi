// ================= .CS =================

using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyLoaiSanPham : Form
    {
        LoaiSanPhamBLL bll =
            new LoaiSanPhamBLL();

        public QuanLyLoaiSanPham()
        {
            InitializeComponent();
        }

        // ================= LOAD =================

        void LoadData()
        {
            dgv_LoaiSanPham.DataSource =
                bll.Lay();
        }

        void ClearData()
        {
            txt_MaLoai.Clear();
            txt_TenLoai.Clear();

            txt_MaLoai.ReadOnly =
                false;
        }

        private void QuanLyLoaiSanPham_Load(
            object sender,
            EventArgs e
        )
        {
            LoadData();
        }

        // ================= CLICK GRID =================

        private void dgv_LoaiSanPham_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_LoaiSanPham.Rows[
                        e.RowIndex
                    ];

                txt_MaLoai.Text =
                    row.Cells["MaLoai"]
                    .Value.ToString();

                txt_TenLoai.Text =
                    row.Cells["TenLoai"]
                    .Value.ToString();

                txt_MaLoai.ReadOnly =
                    true;
            }
        }

        // ================= THÊM =================

        private void btn_ThemLoaiSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            LoaiSanPhamDTO loai =
                new LoaiSanPhamDTO()
                {
                    MaLoai =
                        txt_MaLoai.Text.Trim(),

                    TenLoai =
                        txt_TenLoai.Text.Trim()
                };

            MessageBox.Show(
                bll.Them(loai)
            );

            LoadData();
            ClearData();
        }

        // ================= SỬA =================

        private void btn_SuaLoaiSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            LoaiSanPhamDTO loai =
                new LoaiSanPhamDTO()
                {
                    MaLoai =
                        txt_MaLoai.Text.Trim(),

                    TenLoai =
                        txt_TenLoai.Text.Trim()
                };

            MessageBox.Show(
                bll.Sua(loai)
            );

            LoadData();
        }

        // ================= XÓA =================

        private void btn_XoaLoaiSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            MessageBox.Show(
                bll.Xoa(
                    txt_MaLoai.Text.Trim()
                )
            );

            LoadData();
            ClearData();
        }

        // ================= TÌM KIẾM =================

        private void btn_TimKiemLoaiSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            string tuKhoa = "";

            if (
                !string.IsNullOrWhiteSpace(
                    txt_MaLoai.Text
                )
               )
            {
                tuKhoa =
                    txt_MaLoai.Text.Trim();
            }
            else if (
                !string.IsNullOrWhiteSpace(
                    txt_TenLoai.Text
                )
               )
            {
                tuKhoa =
                    txt_TenLoai.Text.Trim();
            }

            DataTable dt;

            MessageBox.Show(
                bll.TimKiem(
                    tuKhoa,
                    out dt
                )
            );

            dgv_LoaiSanPham.DataSource =
                dt;
        }

        // ================= TẮT FORM =================

        private void btn_TatForm_Click(
            object sender,
            EventArgs e
        )
        {
            this.Close();
        }
    }
}