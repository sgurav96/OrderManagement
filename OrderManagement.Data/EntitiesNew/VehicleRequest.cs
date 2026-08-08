using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("VehicleRequest")]
[Index("MerchantId", Name = "VehicleRequest_MerchantId")]
[Index("Status", Name = "VehicleRequest_Status")]
[Index("TransactionId", Name = "VehicleRequest_TransactionId")]
public partial class VehicleRequest
{
    [Key]
    public int VehicleRequestId { get; set; }

    public long TransactionId { get; set; }

    public int MerchantId { get; set; }

    [StringLength(50)]
    public string? FromNumber { get; set; }

    [StringLength(50)]
    public string? ToNumber { get; set; }

    [Column("SMSBody")]
    public string? Smsbody { get; set; }

    public int? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReminderDate { get; set; }

    public int? ReminderStatus { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column("DateChangedUTC", TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }
}
