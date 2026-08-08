using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Keyless]
[Table("MenuGroupMaster")]
public partial class MenuGroupMaster
{
    public int MenuGroupId { get; set; }

    [StringLength(100)]
    public string? MenuGroupName { get; set; }

    public bool? Status { get; set; }

    public int? SeqNo { get; set; }
}
