using System;
using System.Data;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class QuanLyNhaCungCap : Form
    {
        public QuanLyNhaCungCap()
        {
            InitializeComponent();
        }

        NhaCungCapBLL bll =
            new NhaCungCapBLL();

        // ================= LOAD =================

        void LoadNhaCungCap()
        {
            dgv_NhaCungCap.DataSource =
                bll.LayNhaCungCap();
        }

        void ClearData()
        {
            txt_MaNCC.Clear();
            txt_TenNCC.Clear();
            txt_DiaChi.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();

            txt_MaNCC.ReadOnly =
                false;
        }

        private void QuanLyNhaCungCap_Load(
            object sender,
            EventArgs e
        )
        {
            LoadNhaCungCap();
        }

        // ================= THÊM =================

        private void btn_ThemNhaCungCap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                NhaCungCapDTO ncc =
                    new NhaCungCapDTO();

                ncc.MaNCC =
                    txt_MaNCC.Text.Trim();

                ncc.TenNCC =
                    txt_TenNCC.Text.Trim();

                ncc.DiaChi =
                    txt_DiaChi.Text.Trim();

                ncc.SDT =
                    txt_SDT.Text.Trim();

                ncc.Email =
                    txt_Email.Text.Trim();

                MessageBox.Show(
                    bll.ThemNhaCungCap(
                        ncc
                    )
                );

                LoadNhaCungCap();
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

        private void btn_SuaNhaCungCap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                NhaCungCapDTO ncc =
                    new NhaCungCapDTO();

                ncc.MaNCC =
                    txt_MaNCC.Text.Trim();

                ncc.TenNCC =
                    txt_TenNCC.Text.Trim();

                ncc.DiaChi =
                    txt_DiaChi.Text.Trim();

                ncc.SDT =
                    txt_SDT.Text.Trim();

                ncc.Email =
                    txt_Email.Text.Trim();

                MessageBox.Show(
                    bll.SuaNhaCungCap(
                        ncc
                    )
                );

                LoadNhaCungCap();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= XÓA =================

        private void btn_XoaNhaCungCap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                MessageBox.Show(
                    bll.XoaNhaCungCap(
                        txt_MaNCC.Text.Trim()
                    )
                );

                LoadNhaCungCap();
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

        private void btn_TimKiemNhaCungCap_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                string tuKhoa = "";
                string loaiTim = "";

                if (!string.IsNullOrWhiteSpace(txt_MaNCC.Text))
                {
                    tuKhoa = txt_MaNCC.Text.Trim();
                    loaiTim = "MaNCC";
                }

                else if (!string.IsNullOrWhiteSpace(txt_TenNCC.Text))
                {
                    tuKhoa = txt_TenNCC.Text.Trim();
                    loaiTim = "TenNCC";
                }

                else if (!string.IsNullOrWhiteSpace(txt_SDT.Text))
                {
                    tuKhoa = txt_SDT.Text.Trim();
                    loaiTim = "SDT";
                }

                else if (!string.IsNullOrWhiteSpace(txt_DiaChi.Text))
                {
                    tuKhoa = txt_DiaChi.Text.Trim();
                    loaiTim = "DiaChi";
                }

                else if (!string.IsNullOrWhiteSpace(txt_Email.Text))
                {
                    tuKhoa = txt_Email.Text.Trim();
                    loaiTim = "Email";
                }

                DataTable dt;

                string thongBao =
                    bll.TimKiemNhaCungCap(
                        tuKhoa,
                        loaiTim,
                        out dt
                    );

                MessageBox.Show(
                    thongBao
                );

                dgv_NhaCungCap.DataSource =
                    dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message
                );
            }
        }

        // ================= DATAGRIDVIEW =================

        private void dgv_NhaCungCap_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e
        )
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgv_NhaCungCap.Rows[
                        e.RowIndex
                    ];

                txt_MaNCC.Text =
                    row.Cells["MaNCC"]
                    .Value.ToString();

                txt_TenNCC.Text =
                    row.Cells["TenNCC"]
                    .Value.ToString();

                txt_DiaChi.Text =
                    row.Cells["DiaChi"]
                    .Value.ToString();

                txt_SDT.Text =
                    row.Cells["SDT"]
                    .Value.ToString();

                txt_Email.Text =
                    row.Cells["Email"]
                    .Value.ToString();

                txt_MaNCC.ReadOnly =
                    true;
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
    }
}