using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class TariffDefDtl
{
    [Key]
    public int SrNo { get; set; }

    [Column("TariffID")]
    public int? TariffId { get; set; }

    [StringLength(50)]
    public string? WeekDay { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndTime { get; set; }

    public int ApplRate { get; set; }

    public bool Link { get; set; }

    public int? StepNo { get; set; }

    [ForeignKey("TariffId")]
    [InverseProperty("TariffDefDtls")]
    public virtual TariffDef? Tariff { get; set; }
}
