using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TicketTypeTariff")]
public partial class TicketTypeTariff
{
    [Key]
    public int TicketTypeTariffId { get; set; }

    public int TicketTypeId { get; set; }

    public int TariffId { get; set; }

    public int UserCreated { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? UserModified { get; set; }

    [Column("DateModifiedUTC", TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }
}
