using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("UserRole")]
public partial class UserRole
{
    [Key]
    public int UserRoleId { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    public int? OperatorId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [InverseProperty("UserRole")]
    public virtual ICollection<SystemUser> SystemUsers { get; set; } = new List<SystemUser>();
}
