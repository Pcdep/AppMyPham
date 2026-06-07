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
    public partial class gdUuDai : Form
    {
        private readonly ProductRepository _repo = new ProductRepository();
        private TimeSpan _timeRemaining;
        public gdUuDai()
        {
            InitializeComponent();
        }

        private void ProductCard_Click(object sender, EventArgs e)
        {

        }

        private void gdUuDai_Load(object sender, EventArgs e)
        {
            _timeRemaining = TimeSpan.FromHours(2);
            WireProductCard(ProductCard1, 1);
            WireProductCard(ProductCard6, 6);
            WireProductCard(ProductCard7, 7);
            WireProductCard(ProductCard8, 8);
            UpdateTimeUI();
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


        private void timerFlashSale_Tick(object sender, EventArgs e)
        {
            // Trừ đi 1 giây
            _timeRemaining = _timeRemaining.Subtract(TimeSpan.FromSeconds(1));

            // Kiểm tra nếu hết giờ
            if (_timeRemaining.TotalSeconds <= 0)
            {
                timerFlashSale.Stop();
                _timeRemaining = TimeSpan.Zero; // Giữ ở số 00:00:00

                // Hành động khi hết giờ (Ví dụ: Ẩn nút mua, hiện thông báo)
                // btnMuaNgay.Enabled = false;
                // MessageBox.Show("Đã kết thúc Flash Sale!");
            }

            // Cập nhật lên màn hình
            UpdateTimeUI();
        }

        // Hàm vẽ số ra Label
        private void UpdateTimeUI()
        {
            // ToString("00") để đảm bảo số 5 sẽ hiện là "05"
            lblGio.Text = _timeRemaining.Hours.ToString("00");
            lblPhut.Text = _timeRemaining.Minutes.ToString("00");
            lblGiay.Text = _timeRemaining.Seconds.ToString("00");

            // Nếu thời gian đếm ngược > 24h, bạn có thể cộng ngày vào giờ
            // lblGio.Text = ((int)_timeRemaining.TotalHours).ToString("00");
        }
    }
}
