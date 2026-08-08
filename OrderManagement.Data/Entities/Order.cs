using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OrderManagement.Data.Entities
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required, MaxLength(50)]
        public string OrderNo { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        // Navigation
        public ICollection<OrderLine> OrderLines { get; set; }
    }
}
