using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OrderManagement.Data.Entities
{
    public class OrderLine
    {
        [Key]
        public int OrderLineId { get; set; }

        public int OrderLineNumbr { get; set; }

        // Foreign Keys
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
