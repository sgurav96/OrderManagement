using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("AuditPropertyConfiguration")]
public partial class AuditPropertyConfiguration
{
    [Key]
    [Column("AuditPropertyConfigurationID")]
    public int AuditPropertyConfigurationId { get; set; }

    public int TableId { get; set; }

    [StringLength(50)]
    public string PropertyName { get; set; } = null!;

    public bool AlwaysInclude { get; set; }

    public bool NotInclude { get; set; }

    public int? Relation { get; set; }

    public int? RelationType { get; set; }

    [StringLength(50)]
    public string? DisplayProperty { get; set; }

    [StringLength(50)]
    public string? RelationId { get; set; }
}
