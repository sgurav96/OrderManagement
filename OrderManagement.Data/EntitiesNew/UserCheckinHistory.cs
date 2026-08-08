using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("UserCheckinHistory")]
public partial class UserCheckinHistory
{
    [Key]
    public int UserCheckinId { get; set; }

    public int UserId { get; set; }

    public int EventType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int SiteId { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserCheckinHistories")]
    public virtual SystemUser User { get; set; } = null!;
}
