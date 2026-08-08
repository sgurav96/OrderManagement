using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TransactionPayment")]
public partial class TransactionPayment
{
    [Key]
    public Guid TransactionPaymentId { get; set; }

    public int TransactionId { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExpirationDate { get; set; }
}
