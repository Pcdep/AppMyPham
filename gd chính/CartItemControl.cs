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
    public partial class CartItemControl : UserControl
    {

        public int ProductId { get; private set; }
        public int Quantity { get; private set; }

        // Thêm biến này để lưu giá gốc (đơn giá)
        private decimal _unitPrice;

        public event Action<int, int> QuantityChanged;
        public event Action<int> RemoveClicked;
        public event Action<int, int> BuyClicked;

        public CartItemControl()
        {
            InitializeComponent();
        }


        public void Bind(int productId, string name, int price, string imagePath, int qty)
        {
            ProductId = productId;
            Quantity = qty;
            _unitPrice = price; // Lưu đơn giá vào biến riêng

            lblName.Text = name;

            // Cập nhật giao diện lần đầu
            UpdateUI();

            pic.Image = null; // Reset trước

            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
            {
                // Dùng Task.Run để load ảnh nặng nếu cần, nhưng đơn giản nhất là:
                try
                {
                    using (var stream = new System.IO.FileStream(imagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                    {
                        pic.Image = Image.FromStream(stream); // Nhanh hơn và không khóa file
                    }
                }
                catch { /* Bỏ qua lỗi ảnh hỏng */ }
            }
        }

        private void UpdateUI()
        {
            lblQty.Text = Quantity.ToString();

            // TÍNH TỔNG TIỀN = Đơn giá * Số lượng
            decimal totalPrice = _unitPrice * Quantity;
            lblPrice.Text = totalPrice.ToString("N0") + "đ";
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            Quantity++;
            UpdateUI(); // Cập nhật số và giá tiền NGAY LẬP TỨC trên giao diện

            // Gửi tín hiệu ra bên ngoài để lưu vào DB
            if (QuantityChanged != null) QuantityChanged(ProductId, Quantity);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (Quantity <= 1) return; // Không cho giảm dưới 1

            Quantity--;
            UpdateUI(); // Cập nhật số và giá tiền NGAY LẬP TỨC

            if (QuantityChanged != null) QuantityChanged(ProductId, Quantity);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận trước khi xóa (Tuỳ chọn, giúp UX tốt hơn)
            var result = MessageBox.Show("Bạn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                if (RemoveClicked != null) RemoveClicked(ProductId);
            }
        }
        public void EnableViewMode()
        {
            // Ẩn các nút thao tác thừa
            btnPlus.Visible = false;
            btnMinus.Visible = false;
            btnRemove.Visible = false;

            // Chỉnh lại vị trí số lượng (dịch sang phải chút cho đẹp vì mất nút)
            lblQty.Location = new Point(lblQty.Location.X + 30, lblQty.Location.Y);

            // (Tuỳ chọn) Đổi màu nền nhạt đi để phân biệt
            this.BackColor = Color.WhiteSmoke;
        }

        private void CartItemControl_Load(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnMua_Click(object sender, EventArgs e)
        {
            if (BuyClicked != null) BuyClicked(ProductId, Quantity);
        }
    }
}
