using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("SystemUserType")]
public partial class SystemUserType
{
    [Key]
    public int SystemUserTypeId { get; set; }

    [StringLength(50)]
    public string? Name { get; set; }

    [InverseProperty("SystemUserType")]
    public virtual ICollection<SystemUser> SystemUsers { get; set; } = new List<SystemUser>();
}
