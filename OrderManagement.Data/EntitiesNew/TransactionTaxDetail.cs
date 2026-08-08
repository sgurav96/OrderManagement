using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class TransactionTaxDetail
{
    [Key]
    public long TransactionTaxId { get; set; }

    public long TransactionId { get; set; }

    [Column("TaxID")]
    public int? TaxId { get; set; }

    [StringLength(100)]
    public string? TaxName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TaxPercent { get; set; }

    public int? TaxType { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TaxAmount { get; set; }
}
