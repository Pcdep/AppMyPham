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
    public partial class gdThongBao : Form
    {
        public gdThongBao()
        {
            InitializeComponent();
        }

        private void gdThongBao_Load(object sender, EventArgs e)
        {
            LoadThongBao();
        }

        private void LoadThongBao()
        {
            flpList.Controls.Clear(); // Dọn sạch danh sách cũ

            using (var cn = Db.Open())
            {
                // CÂU SQL THẦN THÁNH: Kết nối 3 bảng (OrderItems, Orders, Products)
                // Để lấy đủ: Tên, Hình, Giá, Số lượng, Địa chỉ, SĐT, Thời gian
                string sql = @"
            SELECT 
                p.Name, 
                p.Price, 
                p.ImagePath, 
                d.Quantity,          -- Lấy số lượng
                o.ReceiverAddress,   -- Lấy địa chỉ lúc đặt
                o.ReceiverPhone,     -- Lấy SĐT lúc đặt
                o.OrderDate,         -- Lấy thời gian
                o.Status             -- Lấy trạng thái
            FROM OrderItems d
            JOIN Orders o ON d.OrderId = o.OrderId
            JOIN Products p ON d.ProductId = p.ProductId
            WHERE o.UserId = @uid
            ORDER BY o.OrderDate DESC"; // Cái mới nhất hiện lên đầu

                using (var cmd = new System.Data.SqlClient.SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@uid", Form1.CurrentUserId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ItemThongBao item = new ItemThongBao();

                            // Lấy dữ liệu từ SQL ra biến
                            string ten = reader["Name"].ToString();
                            string gia = Convert.ToDecimal(reader["Price"]).ToString("N0") + "đ";
                            string hinh = reader["ImagePath"].ToString();
                            string ngay = Convert.ToDateTime(reader["OrderDate"]).ToString("dd/MM HH:mm");
                            string trangThai = "Đặt hàng thành công"; // Hoặc lấy reader["Status"]

                            // Lấy 3 thông tin mới
                            string diaChi = reader["ReceiverAddress"].ToString();
                            string sdt = reader["ReceiverPhone"].ToString();
                            int soLuong = Convert.ToInt32(reader["Quantity"]);

                            // 1. Lấy đơn giá và số lượng từ SQL
                            decimal donGia = Convert.ToDecimal(reader["Price"]);
                          
                            // 2. Nhân lên: Đơn giá * Số lượng
                            decimal tongTien = donGia * soLuong;

                            // 3. Chuyển thành chuỗi để hiển thị
                            string giaHienThi = tongTien.ToString("N0") + "đ"; // Ví dụ: 250.000đ

                            // 4. Truyền vào SetData (Thay biến 'gia' cũ bằng 'giaHienThi')
                            // Lưu ý: Các tham số khác giữ nguyên
                            item.SetData(ten, giaHienThi, trangThai, ngay, hinh, diaChi, sdt, soLuong);

                            // Chỉnh giao diện
                            item.Width = flpList.Width - 40;
                            item.Margin = new Padding(0, 0, 0, 10);

                            flpList.Controls.Add(item);
                        }
                    }
                }
            }
        }
    }
}
