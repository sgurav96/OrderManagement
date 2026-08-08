using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Keyless]
[Table("MenuSubGroupMaster")]
public partial class MenuSubGroupMaster
{
    public int MenuSubGroupId { get; set; }

    [StringLength(100)]
    public string? MenuSubGroupName { get; set; }

    public int? MenuGroupId { get; set; }

    public int? Status { get; set; }

    public int? SeqNo { get; set; }
}
