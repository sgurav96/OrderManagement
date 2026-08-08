using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TicketTariffActivation")]
public partial class TicketTariffActivation
{
    [Key]
    public int TicketTariffId { get; set; }

    public int TicketTypeId { get; set; }

    public int TariffId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Description { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ActivationDateUtc { get; set; }

    public bool? IsProcessed { get; set; }
}
