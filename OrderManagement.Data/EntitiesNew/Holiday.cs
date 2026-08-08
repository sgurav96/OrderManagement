using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Holiday")]
public partial class Holiday
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string? HolidayDescription { get; set; }

    [Column("Strt_DateTime", TypeName = "datetime")]
    public DateTime? StrtDateTime { get; set; }

    [Column("End_DateTime", TypeName = "datetime")]
    public DateTime? EndDateTime { get; set; }

    [StringLength(2)]
    public string? EveryYear { get; set; }

    public int? Day { get; set; }

    [StringLength(20)]
    public string? WeekDay { get; set; }

    public int? Week { get; set; }

    public int? Month { get; set; }

    [StringLength(2)]
    public string? Type { get; set; }

    public int? OperatorId { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }
}
