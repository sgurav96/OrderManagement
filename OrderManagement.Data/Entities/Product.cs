using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OrderManagement.Data.Entities
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(50)]
        public string ProductNo { get; set; }

        [Required, MaxLength(100)]
        public string ProductName { get; set; }

        [MaxLength(200)]
        public string ProductDetails { get; set; }

        public decimal ProductPrice { get; set; }

        [MaxLength(50)]
        public string ProductColor { get; set; }

        [MaxLength(50)]
        public string ProductSize { get; set; }

        // Navigation
        public ICollection<OrderLine> OrderLines { get; set; }
    }
}
