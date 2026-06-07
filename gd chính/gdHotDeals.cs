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
    public partial class gdHotDeals : Form
    {
        public gdHotDeals()
        {
            InitializeComponent();
        }

        private void ProductCard_Click(object sender, EventArgs e)
        {

        }

        private void gdHotDeals_Load(object sender, EventArgs e)
        {
            WireProductCard(ProductCard9, 9);
            WireProductCard(ProductCard10, 10);
            WireProductCard(ProductCard11, 11);
            WireProductCard(ProductCard12, 12);
        }

        private void WireProductCard(Control card, int productId)
        {
            if (card == null) return;

            // 1. Lưu ID sản phẩm vào Tag (để dùng nếu cần)
            card.Tag = productId;

            // 2. Khi bấm vào thẻ chính -> Mở chi tiết
            card.Click += (sender, e) =>
            {
                OpenProductDetail(productId);
            };

            // 3. Khi bấm vào bất kỳ cái gì bên trong thẻ (ảnh, chữ...) -> Cũng mở chi tiết
            foreach (Control child in card.Controls)
            {
                child.Tag = productId; // Gán Tag cho con luôn cho chắc
                child.Click += (sender, e) =>
                {
                    OpenProductDetail(productId);
                };
            }
        }

        // Hàm mở trang chi tiết (Copy logic từ các form khác sang)
        private void OpenProductDetail(int productId)
        {
            // Tạo form chi tiết
            var frmDetail = new FrmProductDetail();

            // Tìm Form Cha (Form1) để nhờ nó mở form con lên Panel chính
            var main = Application.OpenForms["Form1"] as Form1;

            if (main != null)
            {
                // Gọi hàm LoadProduct của FrmProductDetail để truyền dữ liệu sang
                frmDetail.LoadProduct(productId);

                // Nhờ Form1 hiển thị
                main.OpenChildForm(frmDetail);
            }
            else
            {
                // Fallback nếu chạy test lẻ
                frmDetail.LoadProduct(productId);
                frmDetail.Show();
            }
        }

    }
}
