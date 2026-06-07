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
    public partial class ItemThongBao : UserControl
    {
        public ItemThongBao()
        {
            InitializeComponent();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public void SetData(string tenSP, string gia, string trangThai, string thoiGian, string hinhAnh, string diaChi, string sdt, int soLuong)
        {
            // 1. Các cái cũ
            lblTenSP.Text = tenSP;
            lblGia.Text = gia;
            lblTrangThai.Text = trangThai; // Ví dụ: "Đặt hàng thành công"
            if (lblThoiGian != null) lblThoiGian.Text = thoiGian;

            // 2. Load hình ảnh
            if (!string.IsNullOrEmpty(hinhAnh) && System.IO.File.Exists(hinhAnh))
            {
                picHinh.Image = Image.FromFile(hinhAnh);
                picHinh.SizeMode = PictureBoxSizeMode.Zoom;
            }

            // 3. CÁC CÁI MỚI (Address, Phone, Qty)
            // Kiểm tra null để tránh lỗi nếu bạn chưa đặt tên đúng
            if (lblAddress != null) lblAddress.Text = "Đ/c: " + diaChi;
            if (lblPhone != null) lblPhone.Text = "SĐT: " + sdt;
            if (lblQty != null) lblQty.Text = "x" + soLuong;
        }
    }

    }

