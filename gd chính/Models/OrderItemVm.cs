using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gd_chính.Models
{
    public class OrderItemVm
    {
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }      // "Đã giao hàng", "Chờ xử lý"...
        public string ReceiverAddress { get; set; }
        public string ReceiverPhone { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
