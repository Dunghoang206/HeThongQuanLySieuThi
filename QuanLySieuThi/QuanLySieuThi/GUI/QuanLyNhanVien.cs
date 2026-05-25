using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyNhanVien : Form
    {
        public QuanLyNhanVien()
        {
            InitializeComponent();
        }

        NhanVienBLL bll =
            new NhanVienBLL();

        // ================= LOAD =================

        void LoadNhanVien()
        {
            dgv_NhanVien.DataSource =
                bll.LayNhanVien();
        }

        // ================= CLEAR =================

        void ClearData()
        {
            txt_MaNV.Clear();
            txt_HovaTenNhanVien.Clear();
            txt_NgaySinhNhanVien.Clear();
            txt_GioiTinhNhanVien.Clear();
            txt_DiaChiNhanVien.Clear();
            txt_SDTNhanVien.Clear();
            txt_EmailNhanVien.Clear();
            txt_LuongNhanVien.Clear();

            txt_MaNV.ReadOnly =
                false;
        }

        // ================= FORM LOAD =================

        private void QuanLyNhanVien_Load(
            object sender,
            EventArgs e
        )
        {
            LoadNhanVien();
        }

        // ================= THÊM =================

        private void btn_ThemNhanVien_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                NhanVienDTO nv =
                    new NhanVienDTO();

                nv.MaNV =
                    txt_MaNV.Text;

                nv.TenNV =
                    txt_HovaTenNhanVien.Text;

                nv.NgaySinh =
                    DateTime.Parse(
                        txt_NgaySinhNhanVien.Text
                    );

                nv.GioiTinh =
                    txt_GioiTinhNhanVien.Text;

                nv.DiaChi =
                    txt_DiaChiNhanVien.Text;

                nv.SDT =
                    txt_SDTNhanVien.Text;

                nv.Email =
                    txt_EmailNhanVien.Text;

                nv.Luong =
                    float.Parse(
                        txt_LuongNhanVien.Text
                    );

                MessageBox.Show(
                    bll.ThemNhanVien(nv)
                );

                LoadNhanVien();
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

        private void btn_SuaNhanVien_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                NhanVienDTO nv =
                    new NhanVienDTO();

                nv.MaNV =
                    txt_MaNV.Text;

                nv.TenNV =
                    txt_HovaTenNhanVien.Text;

                nv.NgaySinh =
                    DateTime.Parse(
                        txt_NgaySinhNhanVien.Text
                    );

                nv.GioiTinh =
                    txt_GioiTinhNhanVien.Text;

                nv.DiaChi =
                    txt_DiaChiNhanVien.Text;

                nv.SDT =
                    txt_SDTNhanVien.Text;

                nv.Email =
                    txt_EmailNhanVien.Text;

                nv.Luong =
                    float.Parse(
                        txt_LuongNhanVien.Text
                    );

                MessageBox.Show(
                    bll.SuaNhanVien(nv)
                );

                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= XÓA =================

        private void btn_XoaNhanVien_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                MessageBox.Show(
                    bll.XoaNhanVien(
                        txt_MaNV.Text
                    )
                );

                LoadNhanVien();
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

        private void btn_TimKiemNhanVien_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                DataTable dt;

                string thongBao =
                    bll.TimNhanVien(
                        txt_MaNV.Text,
                        out dt
                    );

                dgv_NhanVien.DataSource =
                    dt;

                MessageBox.Show(
                    thongBao
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= DATAGRIDVIEW =================

        private void dgv_NhanVien_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_NhanVien.Rows[
                        e.RowIndex
                    ];

                txt_MaNV.Text =
                    row.Cells["MaNV"]
                    .Value.ToString();

                txt_HovaTenNhanVien.Text =
                    row.Cells["TenNV"]
                    .Value.ToString();

                txt_NgaySinhNhanVien.Text =
                    row.Cells["NgaySinh"]
                    .Value.ToString();

                txt_GioiTinhNhanVien.Text =
                    row.Cells["GioiTinh"]
                    .Value.ToString();

                txt_DiaChiNhanVien.Text =
                    row.Cells["DiaChi"]
                    .Value.ToString();

                txt_SDTNhanVien.Text =
                    row.Cells["SDT"]
                    .Value.ToString();

                txt_EmailNhanVien.Text =
                    row.Cells["Email"]
                    .Value.ToString();

                txt_LuongNhanVien.Text =
                    row.Cells["Luong"]
                    .Value.ToString();

                txt_MaNV.ReadOnly =
                    true;
            }
        }
    }
}