using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Index("DiscountId", Name = "DiscountDetails_DiscountId")]
[Index("TransactionId", Name = "DiscountDetails_TransactionId")]
public partial class DiscountDetail
{
    [Key]
    public long DiscountDetailsId { get; set; }

    public long? DiscountId { get; set; }

    public long? TransactionId { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DiscountAmount { get; set; }
}
