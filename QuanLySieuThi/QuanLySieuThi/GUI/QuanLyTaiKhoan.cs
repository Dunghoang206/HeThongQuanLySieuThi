using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyTaiKhoan : Form
    {
        public QuanLyTaiKhoan()
        {
            InitializeComponent();
        }

        TaiKhoanBLL bll =
            new TaiKhoanBLL();

        // ================= LOAD =================

        void LoadTaiKhoan()
        {
            dgv_TaiKhoan.DataSource =
                bll.LayTaiKhoan();
        }

        // ================= CLEAR =================

        void ClearData()
        {
            txt_TenDangNhap.Clear();
            txt_MatKhau.Clear();
            txt_MaNV.Clear();
            txt_Quyen.Clear();

            txt_TenDangNhap.ReadOnly =
                false;
        }

        // ================= FORM LOAD =================

        private void QuanLyTaiKhoan_Load(
            object sender,
            EventArgs e
        )
        {
            LoadTaiKhoan();
        }

        // ================= THÊM =================

        private void btn_ThemTaiKhoan_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                TaiKhoanDTO tk =
                    new TaiKhoanDTO();

                tk.TenDangNhap =
                    txt_TenDangNhap.Text;

                tk.MatKhau =
                    txt_MatKhau.Text;

                tk.MaNV =
                    txt_MaNV.Text;

                tk.Quyen =
                    txt_Quyen.Text;

                MessageBox.Show(
                    bll.ThemTaiKhoan(tk)
                );

                LoadTaiKhoan();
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

        private void btn_SuaTaiKhoan_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                TaiKhoanDTO tk =
                    new TaiKhoanDTO();

                tk.TenDangNhap =
                    txt_TenDangNhap.Text;

                tk.MatKhau =
                    txt_MatKhau.Text;

                tk.MaNV =
                    txt_MaNV.Text;

                tk.Quyen =
                    txt_Quyen.Text;

                MessageBox.Show(
                    bll.SuaTaiKhoan(tk)
                );

                LoadTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= XÓA =================

        private void btn_XoaTaiKhoan_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                MessageBox.Show(
                    bll.XoaTaiKhoan(
                        txt_TenDangNhap.Text
                    )
                );

                LoadTaiKhoan();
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

        private void btn_TimKiemTaiKhoan_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                string tuKhoa = "";

                if (
                    !string.IsNullOrWhiteSpace(
                        txt_TenDangNhap.Text
                    )
                )
                {
                    tuKhoa =
                        txt_TenDangNhap.Text;
                }
                else if (
                    !string.IsNullOrWhiteSpace(
                        txt_MaNV.Text
                    )
                )
                {
                    tuKhoa =
                        txt_MaNV.Text;
                }
                else if (
                    !string.IsNullOrWhiteSpace(
                        txt_Quyen.Text
                    )
                )
                {
                    tuKhoa =
                        txt_Quyen.Text;
                }

                DataTable dt;

                string thongBao =
                    bll.TimKiemTaiKhoan(
                        tuKhoa,
                        out dt
                    );

                dgv_TaiKhoan.DataSource =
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

        private void dgv_TaiKhoan_CellContentClick_1(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_TaiKhoan.Rows[
                        e.RowIndex
                    ];

                txt_TenDangNhap.Text =
                    row.Cells["TenDangNhap"]
                    .Value.ToString();

                txt_MatKhau.Text =
                    row.Cells["MatKhau"]
                    .Value.ToString();

                txt_MaNV.Text =
                    row.Cells["MaNV"]
                    .Value.ToString();

                txt_Quyen.Text =
                    row.Cells["Quyen"]
                    .Value.ToString();
            }
        }
    }
}