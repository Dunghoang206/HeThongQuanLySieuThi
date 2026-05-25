// ================= .CS =================

using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLySanPham : Form
    {
        SanPhamBLL bll =
            new SanPhamBLL();

        public QuanLySanPham()
        {
            InitializeComponent();
        }

        // ================= LOAD =================

        void LoadData()
        {
            dgv_SanPham.DataSource =
                bll.Lay();
        }

        void LoadLoai()
        {
            cb_MaLoai.DataSource =
                bll.LayLoai();

            cb_MaLoai.DisplayMember =
                "MaLoai";

            cb_MaLoai.ValueMember =
                "MaLoai";
        }

        void ClearData()
        {
            txt_MaSanPham.Clear();
            txt_MaNCC.Clear();
            txt_TenSanPham.Clear();
            txt_SoLuong.Clear();
            txt_NgaySanXuat.Clear();
            txt_NgayHetHan.Clear();
            txt_GiaNhap.Clear();
            txt_GiaBan.Clear();

            txt_MaSanPham.ReadOnly =
                false;
        }

        private void QuanLySanPham_Load(
            object sender,
            EventArgs e
        )
        {
            LoadData();
            LoadLoai();
        }

        // ================= THÊM =================

        private void btn_ThemSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            SanPhamDTO sp =
                new SanPhamDTO()
                {
                    MaSP =
                        txt_MaSanPham.Text,

                    MaNCC =
                        txt_MaNCC.Text,

                    MaLoai =
                        cb_MaLoai.Text,

                    TenSP =
                        txt_TenSanPham.Text,

                    SoLuong =
                        int.Parse(
                            txt_SoLuong.Text
                        ),

                    NgaySX =
                        DateTime.Parse(
                            txt_NgaySanXuat.Text
                        ),

                    NgayHH =
                        DateTime.Parse(
                            txt_NgayHetHan.Text
                        ),

                    GiaNhap =
                        double.Parse(
                            txt_GiaNhap.Text
                        ),

                    GiaBan =
                        double.Parse(
                            txt_GiaBan.Text
                        )
                };

            MessageBox.Show(
                bll.Them(sp)
            );

            LoadData();
            ClearData();
        }

        // ================= SỬA =================

        private void btn_SuaSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            SanPhamDTO sp =
                new SanPhamDTO()
                {
                    MaSP =
                        txt_MaSanPham.Text,

                    MaNCC =
                        txt_MaNCC.Text,

                    MaLoai =
                        cb_MaLoai.Text,

                    TenSP =
                        txt_TenSanPham.Text,

                    SoLuong =
                        int.Parse(
                            txt_SoLuong.Text
                        ),

                    NgaySX =
                        DateTime.Parse(
                            txt_NgaySanXuat.Text
                        ),

                    NgayHH =
                        DateTime.Parse(
                            txt_NgayHetHan.Text
                        ),

                    GiaNhap =
                        double.Parse(
                            txt_GiaNhap.Text
                        ),

                    GiaBan =
                        double.Parse(
                            txt_GiaBan.Text
                        )
                };

            MessageBox.Show(
                bll.Sua(sp)
            );

            LoadData();
        }

        // ================= XÓA =================

        private void btn_XoaSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            MessageBox.Show(
                bll.Xoa(
                    txt_MaSanPham.Text
                )
            );

            LoadData();
            ClearData();
        }

        // ================= TÌM KIẾM =================

        private void btn_TimKiemSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            string tuKhoa = "";

            if (
                !string.IsNullOrWhiteSpace(
                    txt_MaSanPham.Text
                )
               )
            {
                tuKhoa =
                    txt_MaSanPham.Text;
            }
            else if (
                !string.IsNullOrWhiteSpace(
                    txt_TenSanPham.Text
                )
               )
            {
                tuKhoa =
                    txt_TenSanPham.Text;
            }
            else if (
                !string.IsNullOrWhiteSpace(
                    cb_MaLoai.Text
                )
               )
            {
                tuKhoa =
                    cb_MaLoai.Text;
            }
            else if (
                !string.IsNullOrWhiteSpace(
                    txt_MaNCC.Text
                )
               )
            {
                tuKhoa =
                    txt_MaNCC.Text;
            }

            DataTable dt;

            MessageBox.Show(
                bll.TimKiem(
                    tuKhoa,
                    out dt
                )
            );

            dgv_SanPham.DataSource =
                dt;
        }

        // ================= CLICK GRID =================

        private void dgv_SanPham_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_SanPham.Rows[
                        e.RowIndex
                    ];

                txt_MaSanPham.Text =
                    row.Cells["MaSP"]
                    .Value.ToString();

                txt_MaNCC.Text =
                    row.Cells["MaNCC"]
                    .Value.ToString();

                cb_MaLoai.Text =
                    row.Cells["MaLoai"]
                    .Value.ToString();

                txt_TenSanPham.Text =
                    row.Cells["TenSP"]
                    .Value.ToString();

                txt_SoLuong.Text =
                    row.Cells["SLTon"]
                    .Value.ToString();

                txt_NgaySanXuat.Text =
                    row.Cells["NgaySX"]
                    .Value.ToString();

                txt_NgayHetHan.Text =
                    row.Cells["NgayHH"]
                    .Value.ToString();

                txt_GiaNhap.Text =
                    row.Cells["GiaNhap"]
                    .Value.ToString();

                txt_GiaBan.Text =
                    row.Cells["GiaBan"]
                    .Value.ToString();
            }
        }
    }
}