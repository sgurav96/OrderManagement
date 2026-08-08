using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Tax_Tbl")]
public partial class TaxTbl
{
    [Key]
    public int TaxId { get; set; }

    [StringLength(100)]
    public string? TaxUniqueId { get; set; }

    public int? OperatorId { get; set; }

    [StringLength(100)]
    public string? TaxName { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? TaxPercent { get; set; }

    public bool Status { get; set; }

    public int? UserCreated { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    public int? UserModified { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }
}
