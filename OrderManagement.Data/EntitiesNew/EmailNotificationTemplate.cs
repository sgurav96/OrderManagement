using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("EmailNotificationTemplate")]
public partial class EmailNotificationTemplate
{
    [Key]
    public int EmailNotificationTemplateId { get; set; }

    public int TemplateType { get; set; }

    public int SiteId { get; set; }

    public int NotificationType { get; set; }

    [StringLength(100)]
    public string? FromEmail { get; set; }

    [StringLength(200)]
    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    [ForeignKey("SiteId")]
    [InverseProperty("EmailNotificationTemplates")]
    public virtual SiteMaster Site { get; set; } = null!;
}
