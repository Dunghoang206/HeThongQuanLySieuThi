using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySieuThi
{
    public partial class Main_Form : Form
    {
        // ================== BIẾN ==================

        Form currentFormChild;

        string _quyen;

        // ================== CONSTRUCTOR ==================

        public Main_Form(
            string tenNV,
            string quyen
        )
        {
            InitializeComponent();

            label_TenTaiKhoan.Text =
                tenNV;

            label_Quyen.Text =
                quyen;

            _quyen =
                quyen;
        }

        // ================== LOAD ==================

        private void Main_Load(
            object sender,
            EventArgs e
        )
        {

        }

        // ================== KIỂM TRA QUYỀN ==================

        bool KiemTraQuyen()
        {
            if (_quyen == "Nhân Viên")
            {
                MessageBox.Show(
                    "Không đủ quyền để truy cập dữ liệu"
                );

                return false;
            }

            return true;
        }

        // ================== PANEL ==================

        private void Panel_Form_Paint(
            object sender,
            PaintEventArgs e
        )
        {

        }

        // ================== FORM CONTROL ==================

        private void btn_TatForm_Click(
            object sender,
            EventArgs e
        )
        {
            Application.Exit();
        }

        private void btn_AnForm_Click(
            object sender,
            EventArgs e
        )
        {
            this.WindowState =
                FormWindowState.Minimized;
        }

        // ================== MENU ==================

        private void btn_KhachHang_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChildForm(
                new QuanLyKhachHang()
            );
        }

        private void btn_HoaDon_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChildForm(
                new QuanLyHoaDon()
            );
        }

        private void btn_SanPham_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChildForm(
                new QuanLySanPham()
            );
        }

        private void btn_LoaiSanPham_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChildForm(
                new QuanLyLoaiSanPham()
            );
        }

        private void btn_NhaCungCap_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChildForm(
                new QuanLyNhaCungCap()
            );
        }

        private void btn_PhieuNhap_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChildForm(
                new QuanLyPhieuNhap()
            );
        }

        // ================== NHÂN VIÊN ==================

        private void btn_NhanVien_Click(
            object sender,
            EventArgs e
        )
        {
            if (!KiemTraQuyen())
            {
                return;
            }

            OpenChildForm(
                new QuanLyNhanVien()
            );
        }

        // ================== TÀI KHOẢN ==================

        private void btn_TaiKhoan_Click(
            object sender,
            EventArgs e
        )
        {
            if (!KiemTraQuyen())
            {
                return;
            }

            OpenChildForm(
                new QuanLyTaiKhoan()
            );
        }

        // ================== BÁO CÁO ==================

        private void btn_BaoCao_Click(
            object sender,
            EventArgs e
        )
        {
            if (!KiemTraQuyen())
            {
                return;
            }

            OpenChildForm(
                new QuanLyBaoCao()
            );
        }

        // ================== THỐNG KÊ ==================

        private void btn_ThongKe_Click(
            object sender,
            EventArgs e
        )
        {
            if (!KiemTraQuyen())
            {
                return;
            }

            OpenChildForm(
                new QuanLyThongKe()
            );
        }

        // ================== ĐĂNG XUẤT ==================

        private void btn_DangXuat_Click(
            object sender,
            EventArgs e
        )
        {
            Application.Restart();
        }

        // ================== OPEN CHILD FORM ==================

        public void OpenChildForm(
            Form childForm
        )
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild =
                childForm;

            childForm.TopLevel =
                false;

            childForm.FormBorderStyle =
                FormBorderStyle.None;

            childForm.Dock =
                DockStyle.Fill;

            Panel_Form.Controls.Clear();

            Panel_Form.Controls.Add(
                childForm
            );

            Panel_Form.Tag =
                childForm;

            childForm.BringToFront();

            childForm.Show();
        }
    }
}