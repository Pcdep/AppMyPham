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
    public partial class gdDonHang : Form
    {
        private OrderRepository _repo = new OrderRepository();
        public gdDonHang()
        {
            InitializeComponent();
            this.Load += gdDonHang_Load;
        }

        private async void gdDonHang_Load(object sender, EventArgs e)
        {
            // Bật DoubleBuffered để vẽ mượt hơn
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            // CHỈ GỌI HÀM NÀY (Chạy ngầm)
            await LoadOrderHistoryAsync();
        }

        private async Task LoadOrderHistoryAsync()
        {
            // Hiện thông báo "Đang tải..." nếu cần (tùy chọn)

            int userId = Form1.CurrentUserId;
            if (userId == 0) return;

            // --- CHẠY NGẦM (Không làm đơ máy) ---
            // Lấy danh sách từ SQL ở luồng phụ
            List<OrderItemVm> list = await Task.Run(() => _repo.GetOrderHistory(userId));

            // --- CẬP NHẬT GIAO DIỆN (Quay về luồng chính) ---
            flpOrders.Controls.Clear();
            flpOrders.SuspendLayout(); // Tạm ngưng vẽ để add cho nhanh

            if (list.Count == 0)
            {
                Label lbl = new Label { Text = "Bạn chưa có đơn hàng nào!", AutoSize = true, Font = new Font("Segoe UI", 12) };
                flpOrders.Controls.Add(lbl);
            }
            else
            {
                foreach (var item in list)
                {
                    CartItemDonHang control = new CartItemDonHang();
                    control.SetData(item); // Đổ dữ liệu vào
                    control.Margin = new Padding(0, 0, 0, 10);
                    flpOrders.Controls.Add(control);
                }
            }

            flpOrders.ResumeLayout(); // Vẽ lại 1 lần duy nhất -> Mượt!
        }


       
    }
}

