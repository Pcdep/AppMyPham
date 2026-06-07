using gd_chính.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class ProductRepository
{
    public Product GetById(int productId)
    {
        Product p = null;

        using (SqlConnection cn = Db.Open())
        {
            // 1) Lấy thông tin Product
            using (SqlCommand cmd = new SqlCommand(@"
SELECT ProductId, Name, Price, OldPrice, Size, Description, ImagePath, ImagePath2, WarningText, Rating
FROM Products
WHERE ProductId = @id AND IsActive = 1", cn))
            {
                cmd.Parameters.AddWithValue("@id", productId);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;

                    p = new Product
                    {
                        ProductId = (int)r["ProductId"],
                        Name = r["Name"].ToString(),
                        Price = Convert.ToInt32(r["Price"]),
                        OldPrice = r["OldPrice"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["OldPrice"]),
                        Size = r["Size"] == DBNull.Value ? null : r["Size"].ToString(),
                        Description = r["Description"] == DBNull.Value ? null : r["Description"].ToString(),
                        ImagePath = r["ImagePath"] == DBNull.Value ? null : r["ImagePath"].ToString(),
                        ImagePath2 = r["ImagePath2"] == DBNull.Value ? null : r["ImagePath2"].ToString(),
                        WarningText = r["WarningText"] == DBNull.Value ? null : r["WarningText"].ToString(),
                        Rating = r["Rating"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["Rating"]),
                        Benefits = new List<string>()
                    };
                }
            }

            // 2) Lấy Benefits (Lợi ích)
            using (var cmd2 = new SqlCommand(@"
SELECT BenefitText
FROM ProductBenefits
WHERE ProductId = @id
ORDER BY SortOrder", cn))
            {
                cmd2.Parameters.AddWithValue("@id", productId);

                using (var r2 = cmd2.ExecuteReader())
                {
                    while (r2.Read())
                    {
                        p.Benefits.Add(r2["BenefitText"].ToString());
                    }
                }
            }
        }

        return p;
    }

    public List<Product> GetAll()
    {
        var list = new List<Product>();

        using (SqlConnection cn = Db.Open())
        using (SqlCommand cmd = new SqlCommand(@"
SELECT ProductId, Name, Price, OldPrice, ImagePath, Rating
FROM Products
WHERE IsActive = 1
ORDER BY ProductId DESC", cn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                list.Add(new Product
                {
                    ProductId = (int)r["ProductId"],
                    Name = r["Name"].ToString(),
                    Price = (int)r["Price"],
                    OldPrice = r["OldPrice"] == DBNull.Value ? (int?)null : (int)r["OldPrice"],
                    ImagePath = r["ImagePath"] == DBNull.Value ? null : r["ImagePath"].ToString(),
                    Rating = r["Rating"] == DBNull.Value ? (decimal?)null : (decimal)r["Rating"],
                });
            }
        }

        return list;
    }


    public List<Product> SearchProducts(string keyword)
    {
        List<Product> list = new List<Product>();
        try
        {
            using (var cn = Db.Open())
            {
                // Tìm tên có chứa từ khóa (LIKE %keyword%)
                string sql = "SELECT Top 5 * FROM Products WHERE Name LIKE @key";
                // Lưu ý: "Top 5" để chỉ lấy 5 kết quả đầu cho gọn danh sách gợi ý

                using (var cmd = new System.Data.SqlClient.SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product p = new Product();
                            p.ProductId = Convert.ToInt32(reader["ProductId"]);
                            p.Name = reader["Name"].ToString();
                            p.Price = (int)Convert.ToDecimal(reader["Price"]);
                            p.ImagePath = reader["ImagePath"] != DBNull.Value ? reader["ImagePath"].ToString() : "";

                            list.Add(p);
                        }
                    }
                }
            }
        }
        catch { }
        return list;
    }


}
