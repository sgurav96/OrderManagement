using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("AuditLog")]
public partial class AuditLog
{
    [Key]
    public int AuditLogId { get; set; }

    public int? Table { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DataKey { get; set; }

    [Unicode(false)]
    public string? AuditChange { get; set; }

    public int? AuditType { get; set; }

    public int? SystemUserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreated { get; set; }

    public int? OperatorId { get; set; }
}
