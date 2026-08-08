using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TicketType")]
public partial class TicketType
{
    [Key]
    public int TicketTypeId { get; set; }

    [Column("TicketType")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TicketType1 { get; set; }

    public int SiteId { get; set; }

    public int? UserCreated { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    public int? UserModified { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    public bool Active { get; set; }

    public int Type { get; set; }

    public long? StartNo { get; set; }

    public long? EndNo { get; set; }

    public long? CurrentSequence { get; set; }

    [InverseProperty("TicketType")]
    public virtual ICollection<TicketTemplate> TicketTemplates { get; set; } = new List<TicketTemplate>();
}
