using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("MerchantDiscount")]
[Index("DiscountId", "Status", Name = "MerchantDiscount_DiscountId_Status")]
[Index("MerchantId", Name = "MerchantDiscount_MerchantId")]
[Index("TransactionId", Name = "MerchantDiscount_TransactionId")]
public partial class MerchantDiscount
{
    public int DiscountId { get; set; }

    public int MerchantId { get; set; }

    public int? Status { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [StringLength(50)]
    public string? AppVersion { get; set; }

    public int? DeviceType { get; set; }

    [StringLength(200)]
    public string? DeviceToken { get; set; }

    [Key]
    public int MerchantDiscountId { get; set; }

    public long? TransactionId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DiscountAmount { get; set; }

    public int BillType { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal FaceValue { get; set; }
}
