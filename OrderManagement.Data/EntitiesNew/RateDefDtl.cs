using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class RateDefDtl
{
    [Key]
    [Column("RateDtl_Id")]
    public int RateDtlId { get; set; }

    public int? RateDefId { get; set; }

    [Column(TypeName = "decimal(19, 8)")]
    public decimal? Charges { get; set; }

    public int Duration { get; set; }

    public int Period { get; set; }

    [Column("Sr_No")]
    public int? SrNo { get; set; }

    public int? ModifiedBy { get; set; }

    [ForeignKey("RateDefId")]
    [InverseProperty("RateDefDtls")]
    public virtual RateDef? RateDef { get; set; }
}
