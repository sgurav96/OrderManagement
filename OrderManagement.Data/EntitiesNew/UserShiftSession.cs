using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("UserShiftSession")]
public partial class UserShiftSession
{
    [Key]
    public int UserShiftSessionId { get; set; }

    public int UserId { get; set; }

    public int ShiftId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime LoginTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LogOutTime { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? OpeningCash { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ClosingCash { get; set; }

    public int Status { get; set; }
}
