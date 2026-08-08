using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("OperatorMaster")]
public partial class OperatorMaster
{
    [Key]
    public int OperatorId { get; set; }

    [StringLength(100)]
    public string? OperatorName { get; set; }

    [StringLength(100)]
    public string? Address1 { get; set; }

    [StringLength(100)]
    public string? Address2 { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(20)]
    public string? Zip { get; set; }

    [Column("PHome")]
    [StringLength(20)]
    public string? Phome { get; set; }

    [StringLength(20)]
    public string? Cell { get; set; }

    [Column("POffice")]
    [StringLength(20)]
    public string? Poffice { get; set; }

    [StringLength(100)]
    public string? EmailId { get; set; }

    [StringLength(50)]
    public string? WebSite { get; set; }

    public bool? Active { get; set; }

    public int? CreatedBy { get; set; }

    public int? Country { get; set; }

    public int? ModifiedBy { get; set; }

    public int? State { get; set; }

    public bool UseDefaultMerchant { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    public int? SiteCount { get; set; }

    public int CommunicationOperatorId { get; set; }

    [InverseProperty("Operator")]
    public virtual ICollection<Resident> Residents { get; set; } = new List<Resident>();

    [InverseProperty("Operator")]
    public virtual ICollection<SystemUser> SystemUsers { get; set; } = new List<SystemUser>();
}
