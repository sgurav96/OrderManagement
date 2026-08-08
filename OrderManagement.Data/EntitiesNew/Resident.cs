using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Resident")]
public partial class Resident
{
    [Key]
    public int ResidentId { get; set; }

    public int OperatorId { get; set; }

    [StringLength(300)]
    public string? CompanyName { get; set; }

    [StringLength(10)]
    public string? UnitNumber { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    public int State { get; set; }

    public int Country { get; set; }

    [StringLength(10)]
    public string? Zip { get; set; }

    [StringLength(50)]
    public string? CompanyPhone { get; set; }

    [StringLength(50)]
    public string? CompanyEmail { get; set; }

    public int AccountType { get; set; }

    public int Status { get; set; }

    public int CreatedBy { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column("DateModifiedUTC", TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    public int AccountFlag { get; set; }

    public int RevenueType { get; set; }

    public bool TransactionBasedBilling { get; set; }

    [ForeignKey("OperatorId")]
    [InverseProperty("Residents")]
    public virtual OperatorMaster Operator { get; set; } = null!;

    [InverseProperty("Resident")]
    public virtual ICollection<ResidentMember> ResidentMembers { get; set; } = new List<ResidentMember>();
}
