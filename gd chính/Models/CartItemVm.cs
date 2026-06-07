using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gd_chính.Models
{
    public class CartItemVm
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; } // Nên để decimal cho tiền tệ
        public string ImagePath { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
    }
}
