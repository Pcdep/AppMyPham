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
    public partial class gdMuaHang : Form
    {
        private int _userId;
        private int _productId;
        private int _quantity;
        private decimal _totalAmount;
        public Action OnPurchaseSuccess;

        // Gọi Repo sản phẩm để lấy thông tin (Tên, Ảnh, Giá)
        private readonly ProductRepository _productRepo = new ProductRepository();
        private readonly OrderRepository _orderRepo = new OrderRepository();

        private string _userPhone = ""; // <--- THÊM BIẾN NÀY ĐỂ LƯU SĐT
        private string _userAddress = ""; // Lưu tạm địa chỉ nếu có


        public gdMuaHang()
        {
            InitializeComponent();
        }

        private void gdMuaHang_Load(object sender, EventArgs e)
        {

        }

        public void LoadBuyNow(int userId, int productId, int qty)
        {
            _userId = userId;
            _productId = productId;
            _quantity = qty;

            // Lấy thông tin sản phẩm
            var p = _productRepo.GetById(productId);
            if (p == null) return;

            // Gán thông tin chữ
            lblName.Text = p.Name;
            lblPrice.Text = p.Price.ToString("N0") + "đ";
            lblQuantity.Text = qty.ToString();

            _totalAmount = p.Price * qty;
            lblTotal.Text = _totalAmount.ToString("N0") + "đ";

            // --- FIX 1: HIỂN THỊ HÌNH ẢNH ---
            // (Đảm bảo bạn đã đặt tên PictureBox là picProduct trong Design)
            if (!string.IsNullOrEmpty(p.ImagePath) && System.IO.File.Exists(p.ImagePath))
            {
                picProduct.Image = Image.FromFile(p.ImagePath);
                picProduct.SizeMode = PictureBoxSizeMode.Zoom; // Co giãn ảnh cho đẹp
            }
            else
            {
                picProduct.Image = null; // Hoặc ảnh mặc định
            }

            // --- FIX 3: HIỂN THỊ THỜI GIAN ĐẶT HÀNG ---
            // (Đảm bảo bạn đã có Label/TextBox tên là txtThoiGian)
            if (txtThoiGian != null)
            {
                txtThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            }

            // Gọi hàm load địa chỉ user
            LoadUserDataFromSQL();
        }

        private void LoadUserDataFromSQL()
        {
            try
            {
                using (var cn = Db.Open())
                {
                    // Lấy Phone và AddressText
                    var cmd = new System.Data.SqlClient.SqlCommand("SELECT Phone, AddressText FROM Users WHERE UserId = @uid", cn);
                    cmd.Parameters.AddWithValue("@uid", _userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lưu vào biến ngầm (để dùng khi bấm nút Mua)
                            _userPhone = reader["Phone"].ToString();
                            _userAddress = reader["AddressText"].ToString();

                            // --- FIX 2: GÁN RA MÀN HÌNH CHO USER THẤY ---
                            // Kiểm tra null để tránh lỗi nếu bạn chưa tạo control
                            if (txtSDT != null) txtSDT.Text = _userPhone;

                            // Nếu chưa có địa chỉ thì hiện thông báo nhắc nhở
                            if (string.IsNullOrEmpty(_userAddress))
                            {
                                if (txtDiaChi != null) txtDiaChi.Text = "Chưa có địa chỉ (Vui lòng cập nhật)";
                                if (txtDiaChi != null) txtDiaChi.ForeColor = Color.Red;
                            }
                            else
                            {
                                if (txtDiaChi != null) txtDiaChi.Text = _userAddress;
                                if (txtDiaChi != null) txtDiaChi.ForeColor = Color.Black;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show("Lỗi load user: " + ex.Message);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            // 1. Lấy thông tin người nhận (Nếu bạn chưa có TextBox thì thay bằng chuỗi cứng tạm)
            string address = txtDiaChi.Text.Trim();
            string phone = txtSDT.Text.Trim();

            // Kiểm tra rỗng
            if (string.IsNullOrEmpty(_userPhone) || string.IsNullOrEmpty(_userAddress))
            {
                DialogResult dr = MessageBox.Show(
                    "Bạn chưa cập nhật Địa chỉ hoặc SĐT nhận hàng.\nBấm OK để cập nhật ngay!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning);

                if (dr == DialogResult.OK)
                {
                    // Mở form gdDiaChi lên chờ cập nhật
                    gdDiaChi frmUpdate = new gdDiaChi();
                    frmUpdate.ShowDialog(); // Dùng ShowDialog để code dừng lại chờ

                    // Sau khi tắt form cập nhật -> Load lại dữ liệu mới ngay lập tức
                    LoadUserDataFromSQL();

                    // (Tùy chọn) Thông báo người dùng bấm lại nút xác nhận
                    // MessageBox.Show("Đã cập nhật! Vui lòng bấm Xác nhận lần nữa để mua.");
                }
                return; // Dừng lại, chưa mua vội
            }

            // 2. Nếu đủ thông tin -> Mua bình thường
            _orderRepo.CreateOrder(_userId, _productId, _quantity, _totalAmount, _userAddress, _userPhone);

            MessageBox.Show("Đặt hàng thành công!");
            if (OnPurchaseSuccess != null) OnPurchaseSuccess();
            this.Close();
        }





        private void lblQuantity_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
