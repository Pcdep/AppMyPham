using gd_chính.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using static gd_chính.CartItemControl;

public class CartRepository
{
    // 1) Có hàng trong giỏ không? -> để bật/tắt chấm đỏ
    public bool HasItems(int userId)
    {
        using (SqlConnection cn = Db.Open())
        using (SqlCommand cmd = new SqlCommand(
            "SELECT TOP 1 1 FROM CartItems WHERE UserId = @u", cn))
        {
            cmd.Parameters.AddWithValue("@u", userId);
            object result = cmd.ExecuteScalar();
            return result != null;
        }
    }

    // 2) Add vào giỏ: nếu đã có thì cộng dồn Quantity, chưa có thì insert
    public void AddToCart(int userId, int productId, int qty)
    {
        using (SqlConnection cn = Db.Open())
        using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM CartItems WHERE UserId=@u AND ProductId=@p)
    UPDATE CartItems
    SET Quantity = Quantity + @q, AddedAt = GETDATE()
    WHERE UserId=@u AND ProductId=@p
ELSE
    INSERT INTO CartItems(UserId, ProductId, Quantity, AddedAt)
    VALUES (@u, @p, @q, GETDATE())
", cn))
        {
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@p", productId);
            cmd.Parameters.AddWithValue("@q", qty);
            cmd.ExecuteNonQuery();
        }
    }

    // 3) Xóa 1 dòng sản phẩm khỏi giỏ
    public void RemoveItem(int userId, int productId)
    {
        using (SqlConnection cn = Db.Open())
        using (SqlCommand cmd = new SqlCommand(
            "DELETE FROM CartItems WHERE UserId=@u AND ProductId=@p", cn))
        {
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@p", productId);
            cmd.ExecuteNonQuery();
        }
    }

    // 4) Load giỏ để bind lên DataGridView / FlowLayoutPanel
    public List<CartItemVm> GetCartView(int userId)
    {
        var list = new List<CartItemVm>(); // 1. Tạo list rỗng

        using (SqlConnection cn = Db.Open())
        using (SqlCommand cmd = new SqlCommand(@"
        SELECT 
            c.ProductId, 
            p.Name, 
            p.Price, 
            c.Quantity, 
            (p.Price * c.Quantity) AS SubTotal,
            p.ImagePath
        FROM CartItems c
        JOIN Products p ON p.ProductId = c.ProductId
        WHERE c.UserId = @u
        ORDER BY c.AddedAt DESC", cn))
        {
            cmd.Parameters.AddWithValue("@u", userId);

            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            // 2. Chuyển đổi từng dòng DataTable sang đối tượng CartItemVm
            foreach (DataRow row in dt.Rows)
            {
                var item = new CartItemVm
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Name = row["Name"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    SubTotal = Convert.ToDecimal(row["SubTotal"]),
                    // Xử lý ảnh: nếu null thì để chuỗi rỗng
                    ImagePath = row["ImagePath"] != DBNull.Value ? row["ImagePath"].ToString() : ""
                };
                list.Add(item); // Thêm vào list
            }
        }
        return list; // 3. Trả về List (Hết lỗi đỏ bên Form)
    }

    public void UpdateQty(int userId, int productId, int qty)
    {
        using (var cn = Db.Open())
        using (var cmd = new SqlCommand(@"
        UPDATE CartItems
        SET Quantity = @q
        WHERE UserId = @u AND ProductId = @p;", cn))
        {
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@p", productId);
            cmd.Parameters.AddWithValue("@q", qty);
            cmd.ExecuteNonQuery();
        }
    }
}
