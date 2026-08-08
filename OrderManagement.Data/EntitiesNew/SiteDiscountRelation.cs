using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("SiteDiscountRelation")]
public partial class SiteDiscountRelation
{
    [Key]
    public int SiteDiscountId { get; set; }

    public int SiteId { get; set; }

    public int DiscountId { get; set; }

    public int UserCreated { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? UserModified { get; set; }

    [Column("DateModifiedUTC", TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }
}
