using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("TicketNumberSequence")]
public partial class TicketNumberSequence
{
    public int SiteId { get; set; }

    public int SequenceNo { get; set; }

    [Key]
    public int TicketNumberSequenceId { get; set; }
}
