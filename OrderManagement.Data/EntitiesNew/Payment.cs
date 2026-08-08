using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Payment")]
[Index("PaymentId", "TransactionId", Name = "Payment_PaymentId_TransactionId")]
public partial class Payment
{
    [Key]
    public long PaymentId { get; set; }

    public long TransactionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentDateUtc { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    public int PaymentMode { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Cash { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Change { get; set; }

    public int UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeviceId { get; set; }

    public int? ServicePointId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Authkey { get; set; }

    [Column("CCTransactionId")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CctransactionId { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? CardBrand { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? CardType { get; set; }

    [Unicode(false)]
    public string? ProcessorResponse { get; set; }

    [StringLength(50)]
    public string? AppVersion { get; set; }

    [Column("CCStatus")]
    public int? Ccstatus { get; set; }

    [ForeignKey("TransactionId")]
    [InverseProperty("Payments")]
    public virtual Transaction Transaction { get; set; } = null!;
}
