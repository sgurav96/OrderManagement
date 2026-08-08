using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("GeneratedTicketHistory")]
public partial class GeneratedTicketHistory
{
    [Key]
    public int GeneratedTicketHistoryId { get; set; }

    public int? OperatorId { get; set; }

    public int? TicketTypeId { get; set; }

    public int SiteId { get; set; }

    public long TicketNumber { get; set; }

    public int? UserCreated { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    public int? Status { get; set; }

    public bool? IsPrinted { get; set; }
}
