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
    public partial class SearchItem : UserControl
    {
        public SearchItem()
        {
            InitializeComponent();
            // Hiệu ứng khi rê chuột vào (Hover)
            this.MouseEnter += (s, e) => this.BackColor = Color.FromArgb(240, 240, 240); // Xám nhẹ
            this.MouseLeave += (s, e) => this.BackColor = Color.White;

            // Gắn sự kiện hover cho cả các control con để mượt mà hơn
            foreach (Control c in this.Controls)
            {
                c.MouseEnter += (s, e) => this.BackColor = Color.FromArgb(240, 240, 240);
                c.MouseLeave += (s, e) => this.BackColor = Color.White;

                // (Tùy chọn) Nếu muốn bấm vào để mở chi tiết thì gắn sự kiện Click ở đây
                // c.Click += ...
            }
        }

        public void SetData(int id, string name, decimal price, string imagePath)
        {
            this.Tag = id; // Lưu ID sản phẩm vào Tag để sau này dùng
            lblName.Text = name;
            lblPrice.Text = price.ToString("N0") + "đ";

            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
            {
                picImg.Image = Image.FromFile(imagePath);
            }
            else
            {
                picImg.Image = null; // Hoặc ảnh mặc định
            }
        }

        private void SearchItem_Load(object sender, EventArgs e)
        {

        }
    }
}
