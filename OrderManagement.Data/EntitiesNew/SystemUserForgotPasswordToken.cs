using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("SystemUserForgotPasswordToken")]
public partial class SystemUserForgotPasswordToken
{
    [Key]
    public Guid Token { get; set; }

    public int SystemUserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExpirationDateUtc { get; set; }

    [ForeignKey("SystemUserId")]
    [InverseProperty("SystemUserForgotPasswordTokens")]
    public virtual SystemUser SystemUser { get; set; } = null!;
}
