using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("AccModule")]
public partial class AccModule
{
    [Key]
    public int ModuleId { get; set; }

    [StringLength(100)]
    public string? ModuleDesc { get; set; }

    [StringLength(100)]
    public string? ModulePage { get; set; }

    public bool Status { get; set; }

    [StringLength(2)]
    public string? IsLogged { get; set; }

    [StringLength(100)]
    public string? MenuItemName { get; set; }

    [Column("TargetURL")]
    [StringLength(1000)]
    public string? TargetUrl { get; set; }

    public int? SeqNo { get; set; }

    public int? MenuGroupId { get; set; }

    public int? MenuSubGroupId { get; set; }

    public bool? IsSubMenu { get; set; }
}
