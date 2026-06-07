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
    public partial class gdHoTro : Form
    {
        public gdHoTro()
        {
            InitializeComponent();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void gdHoTro_Load(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            // 1. Hiện tin nhắn của MÌNH
            AddMessageToChat(msg, true);
            txtMessage.Clear();

            // 2. Bot trả lời (Giả vờ trễ 1 chút hoặc trả lời ngay)
            string botReply = GetBotResponse(msg);
            AddMessageToChat(botReply, false);
        }

        // Hàm thêm tin nhắn vào khung
        private void AddMessageToChat(string msg, bool isUser)
        {
            ChatItem item = new ChatItem();
            item.Width = flpChat.ClientSize.Width - 10; // Trừ thanh cuộn
            item.SetMessage(msg, isUser);

            flpChat.Controls.Add(item);

            // Tự động cuộn xuống dưới cùng
            flpChat.ScrollControlIntoView(item);
        }

        private string GetBotResponse(string input)
        {
            string text = input.ToLower(); // Chuyển về chữ thường để so sánh

            if (text.Contains("xin chào") || text.Contains("hi") || text.Contains("hello"))
                return "Mivorisa xin chào! Tôi có thể giúp gì cho bạn về son môi và mỹ phẩm ạ?";

            if (text.Contains("giá") || text.Contains("bao nhiêu tiền"))
                return "Giá sản phẩm bên em dao động từ 100k - 900k tùy loại ạ. Bạn có thể vào mục 'Khám Phá' để xem giá chi tiết nhé!";

            if (text.Contains("địa chỉ") || text.Contains("ở đâu"))
                return "Shop em ở Cà Mau ạ. Bên em có ship COD toàn quốc nhé!";

            if (text.Contains("giao hàng") || text.Contains("ship"))
                return "Thời gian giao hàng từ 2-4 ngày tùy khu vực ạ.";

            if (text.Contains("đổi trả") || text.Contains("bảo hành"))
                return "Mivorisa hỗ trợ đổi trả trong 7 ngày nếu lỗi do nhà sản xuất ạ.";

            if (text.Contains("tư vấn") || text.Contains("da dầu") || text.Contains("da khô"))
                return "Để tư vấn kỹ hơn về da, bạn vui lòng để lại SĐT, chuyên viên sẽ gọi lại sau 5 phút ạ!";

            // Mặc định nếu không hiểu
            return "Em chưa hiểu ý bạn lắm. Bạn có thể hỏi rõ hơn hoặc gọi hotline 0987654321 để được hỗ trợ gấp nhé!";
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSend_Click(sender, e);
                e.SuppressKeyPress = true; // Chặn tiếng 'ding' của window
            }
        }

        private void flpChat_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
