using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("SiteShift")]
public partial class SiteShift
{
    [Key]
    public int ShiftId { get; set; }

    public int SiteId { get; set; }

    [StringLength(50)]
    public string ShiftName { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime StartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndTime { get; set; }

    public bool Status { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    [ForeignKey("SiteId")]
    [InverseProperty("SiteShifts")]
    public virtual SiteMaster Site { get; set; } = null!;
}
