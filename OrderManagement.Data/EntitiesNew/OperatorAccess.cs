using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("OperatorAccess")]
public partial class OperatorAccess
{
    [Key]
    public long OperatorAccessId { get; set; }

    public int OperatorId { get; set; }

    public int ModuleId { get; set; }

    [StringLength(2)]
    public string? ViewPerm { get; set; }

    [StringLength(2)]
    public string? FullPerm { get; set; }

    [StringLength(2)]
    public string? NoPerm { get; set; }
}
