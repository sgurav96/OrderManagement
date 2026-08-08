using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Data.Entities
{
    public class OrderLineRaw
    {
        public string OrderNo { get; set; }
        public int OrderLineNumbr { get; set; }
        public string Productno { get; set; }
        public string ProductName { get; set; }
        public string ProductDetails { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductColor { get; set; }
        public string ProductSize { get; set; }
        public string CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; } = string.Empty;
    }
}
