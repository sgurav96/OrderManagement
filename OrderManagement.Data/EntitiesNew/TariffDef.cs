using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TariffDef")]
public partial class TariffDef
{
    [Key]
    [Column("TariffID")]
    public int TariffId { get; set; }

    [StringLength(100)]
    public string? TariffName { get; set; }

    public int? OperatorId { get; set; }

    public int? RateDefId { get; set; }

    public int? TariffType { get; set; }

    public int CrossOverrule { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Minimum { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DailyMax { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal WeeklyMax { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal OverallMax { get; set; }

    public int ExpirationTmFlag { get; set; }

    public int DayDefinition { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FixedTime { get; set; }

    public int MaxType { get; set; }

    [StringLength(100)]
    public string? TariffDescription { get; set; }

    public int? DisplayStep { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    public int GracePeriod { get; set; }

    [InverseProperty("Tariff")]
    public virtual ICollection<TariffDefDtl> TariffDefDtls { get; set; } = new List<TariffDefDtl>();
}
