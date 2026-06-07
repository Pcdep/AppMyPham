using gd_chính.Models;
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
    public partial class CartItemDonHang : UserControl
    {
        public CartItemDonHang()
        {
            InitializeComponent();
        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CartItemDonHang_Load(object sender, EventArgs e)
        {

        }

        public void SetData(OrderItemVm item)
        {
            // 1. Thông tin sản phẩm
            lblTenSP.Text = item.ProductName;
            decimal tongTien = item.Price * item.Quantity;
            lblGia.Text = tongTien.ToString("N0") + "đ";
            lblQty.Text = "x" + item.Quantity;

            // 2. Thông tin đơn hàng (như trong ảnh bạn gửi)
            lblStatus.Text = item.Status;
            lblAddress.Text = "Đ/c: " + item.ReceiverAddress;
            lblPhone.Text = "SĐT: " + item.ReceiverPhone;

            // 3. Xử lý màu sắc trạng thái (Tùy chọn cho đẹp)
            if (item.Status == "Đã giao hàng") lblStatus.ForeColor = Color.Green;
            else if (item.Status == "Đã hủy") lblStatus.ForeColor = Color.Red;
            else lblStatus.ForeColor = Color.Orange;

            // 4. Load ảnh (copy hàm LoadImage an toàn từ bài trước)
            if (!string.IsNullOrEmpty(item.ImagePath))
            {
                try { picImg.Image = Image.FromFile(item.ImagePath); }
                catch { picImg.Image = null; } // Hoặc ảnh mặc định
            }
        }
    }
}
