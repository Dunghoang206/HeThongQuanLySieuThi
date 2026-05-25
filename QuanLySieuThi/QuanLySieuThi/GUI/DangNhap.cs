using System;
using System.Windows.Forms;
using QuanLySieuThi.BLL;
using QuanLySieuThi.DTO;

namespace QuanLySieuThi
{
    public partial class Login_Form : Form
    {
        LoginBLL bll = new LoginBLL();

        public Login_Form()
        {
            InitializeComponent();
        }

        private void txt_TaiKhoan_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void txt_MatKhau_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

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

        private void btn_DangNhap_Click(
            object sender,
            EventArgs e
        )
        {
            LoginDTO login =
                new LoginDTO();

            login.TenDangNhap =
                txt_TaiKhoan.Text;

            login.MatKhau =
                txt_MatKhau.Text;

            LoginDTO tk =
                bll.DangNhap(login);

            if (tk != null)
            {
                Main_Form main =
                    new Main_Form(
                        tk.TenNV,
                        tk.Quyen
                    );

                main.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Sai tài khoản hoặc mật khẩu",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}