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
using System.Threading.Tasks;
using static gd_chính.CartItemControl;

namespace gd_chính
{
    public partial class gdGioiHang : Form
    {

        private int _userId;
        private readonly CartRepository _cartRepo = new CartRepository();
        public gdGioiHang()
        {
            InitializeComponent();
        }
        public async void ReloadCartAsync(int userId)
        {
            _userId = userId;

            // 1. (Tuỳ chọn) Hiện trạng thái đang tải
            // lblStatus.Text = "Đang tải dữ liệu..."; 
            // flowCartItems.Visible = false; // Ẩn đi để đỡ nháy

            // 2. Chạy việc lấy dữ liệu ở luồng phụ (Background Thread)
            // Lúc này giao diện vẫn mượt, người dùng vẫn kéo thả chuột được
            List<CartItemVm> items = null;

            await Task.Run(() =>
            {
                // Gọi xuống Repo lấy dữ liệu (việc này nặng nhất)
                items = _cartRepo.GetCartView(userId) ?? new List<CartItemVm>();
            });

            // 3. Sau khi await xong, code tự quay về luồng chính để vẽ giao diện
            flowCartItems.SuspendLayout();
            flowCartItems.Controls.Clear();

            foreach (var it in items)
            {
                var card = new CartItemControl();

                // Không cần tính toán width phức tạp ở đây nữa
                // Chỉ cần set tạm một số, lát nữa ResizeCartItems sẽ lo
                card.Width = flowCartItems.ClientSize.Width - 50;
                card.Height = 238;

                card.Bind(it.ProductId, it.Name, (int)it.Price, it.ImagePath, it.Quantity);

                card.QuantityChanged += Card_QuantityChanged;
                card.RemoveClicked += Card_RemoveClicked;

                card.BuyClicked += (productId, qty) =>
                {
                    // ... (Code tạo form mua hàng cũ) ...
                    var frmCheckout = new gdMuaHang();
                    var main = Application.OpenForms["Form1"] as Form1;
                    if (main != null) main.OpenChildForm(frmCheckout);

                    frmCheckout.LoadBuyNow(_userId, productId, qty);

                    // --- SỬA ĐOẠN NÀY ---
                    frmCheckout.OnPurchaseSuccess = () =>
                    {
                        // 1. Xóa trong Database
                        _cartRepo.RemoveItem(_userId, productId);

                        // 2. Load lại dữ liệu giỏ hàng
                        ReloadCartAsync(_userId);

                        // 3. Cập nhật chấm đỏ
                        if (main != null)
                        {
                            main.NotifyCartChanged();

                            // QUAN TRỌNG: Mở lại form Giỏ Hàng lên Panel (vì nó đang bị ẩn)
                            main.OpenChildForm(this);

                            // QUAN TRỌNG: Giữ cho nút "Giỏ hàng" bên trái vẫn sáng
                            // (Đề phòng trường hợp nó bị reset)
                            main.SetActiveMenuButton(main.btnGioHang); // Cần sửa btnGioHang thành public ở Form1
                        }
                    };
                };

                flowCartItems.Controls.Add(card);
               
            }
            ResizeCartItems();
            flowCartItems.ResumeLayout(true);
            // flowCartItems.Visible = true; // Hiện lại
        }

        private void Card_QuantityChanged(int productId, int newQty)
        {
            // 1. Chỉ cập nhật Database ngầm (không ReloadCart ngay để đỡ giật)
            _cartRepo.UpdateQty(_userId, productId, newQty);

            // 2. Cập nhật lại tổng tiền giỏ hàng (nếu bạn có Label tổng tiền ở dưới cùng)
            // UpdateTotalOrderPrice(); 

            // 3. Cập nhật chấm đỏ ở Form chính
            var main = Application.OpenForms["Form1"] as Form1;
            if (main != null) main.RefreshCartDot();

            // LƯU Ý: Không gọi ReloadCart(_userId) ở đây nữa thì trải nghiệm sẽ mượt hơn.
            // Vì hàm UpdateUI bên trong CartItemControl đã lo việc hiển thị đúng số rồi.
        }

        private void Card_RemoveClicked(int productId)
        {
            _cartRepo.RemoveItem(_userId, productId);
            ReloadCartAsync(_userId);
            var main = Application.OpenForms["Form1"] as Form1;
            if (main != null) main.RefreshCartDot();
        }

        private void ResizeCartItems()
        {
            if (flowCartItems == null || flowCartItems.Controls.Count == 0) return;

            flowCartItems.SuspendLayout();

            // Lấy chiều rộng vùng hiển thị
            // Trừ đi Padding 2 bên (nếu có) và trừ thêm 10px để hở ra một chút cho đẹp
            int properWidth = flowCartItems.ClientSize.Width - flowCartItems.Padding.Horizontal - 10;

            foreach (Control c in flowCartItems.Controls)
            {
                // Chỉ chỉnh chiều rộng nếu nó chưa đúng
                if (c.Width != properWidth)
                {
                    c.Width = properWidth;
                }

                flowCartItems.ResumeLayout(true);
            }
        }

        private void gdGioiHang_Load(object sender, EventArgs e)
        {
            this.flowCartItems.SizeChanged += (s, ev) => ResizeCartItems();
        }

       
    }
}
