using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class ResidentVehicle
{
    [Key]
    public int VehicleId { get; set; }

    public int MemberId { get; set; }

    [StringLength(50)]
    public string LicensePlate { get; set; } = null!;

    public int Make { get; set; }

    public int Model { get; set; }

    [StringLength(100)]
    public string? ModelDesc { get; set; }

    public int Color { get; set; }

    public int Year { get; set; }

    [StringLength(20)]
    public string? SpaceNumber { get; set; }

    [StringLength(50)]
    public string? TicketId { get; set; }

    public int? SiteId { get; set; }

    public int? TicketStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpirationDate { get; set; }

    public int CreatedBy { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column("DateModifiedUTC", TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ActivationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReactivationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelDate { get; set; }

    public int TariffId { get; set; }

    [ForeignKey("MemberId")]
    [InverseProperty("ResidentVehicles")]
    public virtual ResidentMember Member { get; set; } = null!;
}
