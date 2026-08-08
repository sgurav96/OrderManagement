using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("AccessControl")]
public partial class AccessControl
{
    [Key]
    public long AccessControlId { get; set; }

    public int ModuleId { get; set; }

    [StringLength(2)]
    public string? ViewPerm { get; set; }

    [StringLength(2)]
    public string? FullPerm { get; set; }

    [StringLength(2)]
    public string? NoPerm { get; set; }

    public int? ModifiedBy { get; set; }

    public int? UserRoleId { get; set; }
}
