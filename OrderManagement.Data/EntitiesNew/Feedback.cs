using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Feedback")]
public partial class Feedback
{
    [Key]
    public int FeedbackId { get; set; }

    public int MerchantId { get; set; }

    public int DeviceType { get; set; }

    [Column("OSInfo")]
    [StringLength(10)]
    public string Osinfo { get; set; } = null!;

    public string FeedbackText { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string AppVersion { get; set; } = null!;

    [Column("CreatedDateUTC", TypeName = "datetime")]
    public DateTime CreatedDateUtc { get; set; }
}
