using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("InvoiceState")]
public partial class InvoiceState
{
    [Key]
    public long InvoiceStateId { get; set; }

    public long InvoiceNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SiteName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string SiteAddress { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string OperatorName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string OperatorAddress { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string ResidentName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string ResidentAddress { get; set; } = null!;

    public int SiteId { get; set; }
}
