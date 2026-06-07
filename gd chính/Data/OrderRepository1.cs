using gd_chính.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class OrderRepository
{
    public List<OrderItemVm> GetOrderHistory(int userId)
    {
        List<OrderItemVm> list = new List<OrderItemVm>();

        using (SqlConnection cn = Db.Open())
        {
            // Kết nối 3 bảng: OrderItems (Chi tiết) -> Orders (Trạng thái/Địa chỉ) -> Products (Tên/Hình)
            string query = @"
                SELECT 
                    o.OrderId, o.Status, o.ReceiverAddress, o.ReceiverPhone, o.OrderDate,
                    p.Name, p.ImagePath, 
                    d.Quantity, d.Price
                FROM OrderItems d
                JOIN Orders o ON d.OrderId = o.OrderId
                JOIN Products p ON d.ProductId = p.ProductId
                WHERE o.UserId = @uid
                ORDER BY o.OrderDate DESC"; // Đơn mới nhất lên đầu

            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new OrderItemVm
                        {
                            OrderId = Convert.ToInt32(reader["OrderId"]),
                            Status = reader["Status"].ToString(),
                            ReceiverAddress = reader["ReceiverAddress"].ToString(),
                            ReceiverPhone = reader["ReceiverPhone"].ToString(),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),

                            ProductName = reader["Name"].ToString(),
                            ImagePath = reader["ImagePath"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Price = Convert.ToDecimal(reader["Price"])
                        });
                    }
                }
            }
        }
        return list;
    }


    public void CreateOrder(int userId, int productId, int quantity, decimal totalAmount, string address, string phone)
    {
        using (System.Data.SqlClient.SqlConnection cn = Db.Open())
        {
            // 1. INSERT vào bảng Orders và lấy ID vừa tạo
            string sqlOrder = @"
            INSERT INTO Orders (UserId, OrderDate, TotalAmount, Status, ReceiverAddress, ReceiverPhone) 
            VALUES (@uid, GETDATE(), @total, N'Chờ xử lý', @addr, @phone);
            SELECT SCOPE_IDENTITY();"; // Lệnh này trả về ID của đơn hàng vừa tạo

            int newOrderId = 0;

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sqlOrder, cn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@total", totalAmount);
                cmd.Parameters.AddWithValue("@addr", address); // Địa chỉ lấy từ ô nhập
                cmd.Parameters.AddWithValue("@phone", phone);  // SĐT lấy từ ô nhập

                // Chạy lệnh và lấy ID trả về
                newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            // 2. INSERT vào bảng OrderItems (Chi tiết món hàng)
            // Cần lấy giá hiện tại của sản phẩm để lưu lại (phòng hờ sau này giá đổi)
            string sqlItem = @"
            INSERT INTO OrderItems (OrderId, ProductId, Quantity, Price)
            SELECT @oid, @pid, @qty, Price FROM Products WHERE ProductId = @pid";

            using (System.Data.SqlClient.SqlCommand cmdItem = new System.Data.SqlClient.SqlCommand(sqlItem, cn))
            {
                cmdItem.Parameters.AddWithValue("@oid", newOrderId);
                cmdItem.Parameters.AddWithValue("@pid", productId);
                cmdItem.Parameters.AddWithValue("@qty", quantity);
                // cmdItem.Parameters.AddWithValue("@price", ...); // Đã lấy trực tiếp từ bảng Products trong câu SQL trên

                cmdItem.ExecuteNonQuery();
            }
        }
    }


}
