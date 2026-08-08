using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class ResidentMember
{
    [Key]
    public int MemberId { get; set; }

    public int ResidentId { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    public string UserLogin { get; set; } = null!;

    [StringLength(200)]
    public string Password { get; set; } = null!;

    public int Status { get; set; }

    public bool IsAdminstrator { get; set; }

    public bool ReceiveNotifications { get; set; }

    public int? DeviceType { get; set; }

    [StringLength(200)]
    public string? DeviceToken { get; set; }

    public int BillType { get; set; }

    public int CreatedBy { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column("DateModifiedUTC", TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    [InverseProperty("Member")]
    public virtual ICollection<MemberTransaction> MemberTransactions { get; set; } = new List<MemberTransaction>();

    [ForeignKey("ResidentId")]
    [InverseProperty("ResidentMembers")]
    public virtual Resident Resident { get; set; } = null!;

    [InverseProperty("Member")]
    public virtual ICollection<ResidentVehicle> ResidentVehicles { get; set; } = new List<ResidentVehicle>();

    [InverseProperty("Member")]
    public virtual ICollection<ValidationSticker> ValidationStickers { get; set; } = new List<ValidationSticker>();
}
