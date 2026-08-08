using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("RateDef")]
public partial class RateDef
{
    [Key]
    public int RateDefId { get; set; }

    [StringLength(250)]
    public string? Description { get; set; }

    public int? DayChange { get; set; }

    [Column(TypeName = "decimal(19, 8)")]
    public decimal? FixedRate { get; set; }

    public int? FixedPeriod { get; set; }

    public int? PeriodFlag { get; set; }

    public int FixedVariFlag { get; set; }

    public int? Active { get; set; }

    public int ExpirationTmFlag { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Max { get; set; }

    public int MaxType { get; set; }

    public int? OperatorId { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    [InverseProperty("RateDef")]
    public virtual ICollection<RateDefDtl> RateDefDtls { get; set; } = new List<RateDefDtl>();
}
