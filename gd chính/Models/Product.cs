using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gd_chính.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public int? OldPrice { get; set; }
        public string Size { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public decimal? Rating { get; set; }
        public string ImagePath2 { get; set; }
        public string WarningText { get; set; }
        public System.Collections.Generic.List<string> Benefits { get; set; }
    }
}
