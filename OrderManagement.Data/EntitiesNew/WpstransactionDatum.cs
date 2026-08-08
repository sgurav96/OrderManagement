using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("WPSTransactionData")]
public partial class WpstransactionDatum
{
    [Key]
    public long Id { get; set; }

    public Guid TransactionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CommitDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpirationDateTime { get; set; }

    [StringLength(50)]
    public string? CustomerAidType { get; set; }

    [StringLength(50)]
    public string? CustomerAidValue { get; set; }

    public Guid? CustomerId { get; set; }

    [StringLength(50)]
    public string? TransactionCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TransactionAmount { get; set; }

    [StringLength(50)]
    public string? SalesCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesAmount { get; set; }

    [StringLength(50)]
    public string? ReductionCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ReductionAmount { get; set; }

    [StringLength(50)]
    public string? TaxCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TaxAmount { get; set; }

    [StringLength(50)]
    public string? ChaneOwedCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ChangeOwedAmount { get; set; }

    [StringLength(50)]
    public string? AmountToPayCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? AmountToPay { get; set; }

    [StringLength(50)]
    public string? PrepaidAmountCurrency { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PrepaidAmount { get; set; }

    [StringLength(50)]
    public string? TransactionStatus { get; set; }

    public Guid? CarParkId { get; set; }

    public int? SiteId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }
}
