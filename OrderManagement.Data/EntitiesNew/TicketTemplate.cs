using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TicketTemplate")]
public partial class TicketTemplate
{
    [Key]
    public int TicketTemplateId { get; set; }

    [StringLength(100)]
    public string TemplateName { get; set; } = null!;

    public int SiteId { get; set; }

    public int TicketTypeId { get; set; }

    public string Template { get; set; } = null!;

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    [ForeignKey("SiteId")]
    [InverseProperty("TicketTemplates")]
    public virtual SiteMaster Site { get; set; } = null!;

    [ForeignKey("TicketTypeId")]
    [InverseProperty("TicketTemplates")]
    public virtual TicketType TicketType { get; set; } = null!;
}
