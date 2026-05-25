using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyChiTietPhieuNhap : Form
    {
        public QuanLyChiTietPhieuNhap()
        {
            InitializeComponent();
        }

        ChiTietPhieuNhapBLL bll =
            new ChiTietPhieuNhapBLL();

        // ================= LOAD =================

        void LoadChiTietPhieuNhap()
        {
            dgv_ChiTietPhieuNhap.DataSource =
                bll.Lay();
        }

        // ================= CLEAR =================

        void ClearData()
        {
            txt_MaCTPN.Clear();
            txt_MaPhieuNhap.Clear();
            txt_MaSanPham.Clear();
            txt_SoLuongNhap.Clear();
            txt_GiaNhap.Clear();
        }

        // ================= FORM LOAD =================

        private void QuanLyChiTietPhieuNhap_Load(
            object sender,
            EventArgs e
        )
        {
            LoadChiTietPhieuNhap();
        }

        // ================= THÊM =================

        private void btn_ThemChiTietPhieuNhap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                ChiTietPhieuNhapDTO ct =
                    new ChiTietPhieuNhapDTO();

                ct.MaCTPN =
                    txt_MaCTPN.Text;

                ct.MaPN =
                    txt_MaPhieuNhap.Text;

                ct.MaSP =
                    txt_MaSanPham.Text;

                ct.SoLuong =
                    int.Parse(
                        txt_SoLuongNhap.Text
                    );

                ct.GiaNhap =
                    double.Parse(
                        txt_GiaNhap.Text
                    );

                MessageBox.Show(
                    bll.Them(ct)
                );

                LoadChiTietPhieuNhap();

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

        private void btn_SuaChiTietPhieuNhap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                ChiTietPhieuNhapDTO ct =
                    new ChiTietPhieuNhapDTO();

                ct.MaCTPN =
                    txt_MaCTPN.Text;

                ct.MaPN =
                    txt_MaPhieuNhap.Text;

                ct.MaSP =
                    txt_MaSanPham.Text;

                ct.SoLuong =
                    int.Parse(
                        txt_SoLuongNhap.Text
                    );

                ct.GiaNhap =
                    double.Parse(
                        txt_GiaNhap.Text
                    );

                MessageBox.Show(
                    bll.Sua(ct)
                );

                LoadChiTietPhieuNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= XÓA =================

        private void btn_XoaChiTietPhieuNhap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                MessageBox.Show(
                    bll.Xoa(
                        txt_MaCTPN.Text
                    )
                );

                LoadChiTietPhieuNhap();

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

        private void btn_TimKiemChiTietPhieuNhap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                DataTable dt;

                string thongBao =
                    bll.TimKiem(
                        txt_MaCTPN.Text,
                        out dt
                    );

                dgv_ChiTietPhieuNhap.DataSource =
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

        private void dgv_ChiTietPhieuNhap_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_ChiTietPhieuNhap.Rows[
                        e.RowIndex
                    ];

                txt_MaCTPN.Text =
                    row.Cells["MaCTPN"]
                    .Value.ToString();

                txt_MaPhieuNhap.Text =
                    row.Cells["MaPN"]
                    .Value.ToString();

                txt_MaSanPham.Text =
                    row.Cells["MaSP"]
                    .Value.ToString();

                txt_SoLuongNhap.Text =
                    row.Cells["SoLuong"]
                    .Value.ToString();

                txt_GiaNhap.Text =
                    row.Cells["GiaNhap"]
                    .Value.ToString();
            }
        }

        // ================= TẮT FORM =================

        private void btn_TatForm_Click(
            object sender,
            EventArgs e
        )
        {
            this.Close();
        }

        // ================= BUTTON KHÁC =================

        private void btn_InHoaDon_Click(
            object sender,
            EventArgs e
        )
        {

        }
    }
}