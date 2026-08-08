using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class PushNotification
{
    [Key]
    public int PushNotificationId { get; set; }

    public int DeviceType { get; set; }

    [StringLength(200)]
    public string DeviceToken { get; set; } = null!;

    [StringLength(300)]
    public string Description { get; set; } = null!;

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int MemberId { get; set; }
}
