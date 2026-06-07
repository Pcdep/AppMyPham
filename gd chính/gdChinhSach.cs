using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gd_chính
{
    public partial class gdChinhSach : Form
    {
        public gdChinhSach()
        {
            InitializeComponent();
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Tìm Form1 cha
            Form1 main = Application.OpenForms["Form1"] as Form1;
            if (main != null)
            {
                // Mở lại giao diện Tài Khoản
                main.OpenChildForm(new gdTaiKhoan());

                // (Mẹo) Làm sáng lại nút menu Tài khoản bên trái cho đồng bộ
                main.SetActiveMenuButton(main.btnTaiKhoan);
            }
        }
    }
}
