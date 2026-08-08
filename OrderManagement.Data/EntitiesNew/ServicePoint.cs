using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("ServicePoint")]
public partial class ServicePoint
{
    [Key]
    public int ServicePointId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ServicePointName { get; set; }

    public int? SiteId { get; set; }
}
