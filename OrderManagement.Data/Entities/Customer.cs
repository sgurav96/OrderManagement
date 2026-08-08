using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OrderManagement.Data.Entities
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required, MaxLength(50)]
        public string CustomerNo { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string CustomerAddress { get; set; } = string.Empty;

        // Navigation
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
