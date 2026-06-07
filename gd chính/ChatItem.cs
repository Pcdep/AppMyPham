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
    public partial class ChatItem : UserControl
    {
        public ChatItem()
        {
            InitializeComponent();
            this.BackColor = Color.Transparent;
        }

        private void ChatItem_Load(object sender, EventArgs e)
        {

        }


        public void SetMessage(string message, bool isUser)
        {
            // 1. Gán nội dung
            lblMsg.Text = message;

            // 2. ÉP XUỐNG DÒNG (Quan trọng)
            // Quy định chiều rộng tối đa của chữ là 250px. 
            // Nếu dài hơn nó sẽ tự xuống dòng, đẩy chiều cao lên.
            lblMsg.MaximumSize = new Size(550, 0);

            // 3. Tính toán lại kích thước Panel theo kích thước chữ
            // Cộng thêm 20px padding để bong bóng to hơn chữ một chút cho đẹp
            pnBubble.Width = lblMsg.Width + 20;
            pnBubble.Height = lblMsg.Height + 20;

            // Đặt chữ nằm giữa bong bóng
            lblMsg.Location = new Point(10, 10);

            // 4. Chỉnh vị trí bong bóng (Trái/Phải)
            if (isUser)
            {
                // --- NGƯỜI DÙNG (Phải - Hồng) ---
                pnBubble.FillColor = Color.LightPink;
                lblMsg.ForeColor = Color.Black;

                // Đẩy sang phải: (Chiều rộng form - Chiều rộng bong bóng - 10px)
                int x = this.Width - pnBubble.Width - 10;
                pnBubble.Location = new Point(x, 5);
            }
            else
            {
                // --- BOT (Trái - Trắng) ---
                pnBubble.FillColor = Color.White;
                lblMsg.ForeColor = Color.Black;

                // Đẩy sang trái
                pnBubble.Location = new Point(10, 5);
            }

            // 5. Chỉnh chiều cao của cả dòng chat
            this.Height = pnBubble.Height + 15;
        }
    }
}
