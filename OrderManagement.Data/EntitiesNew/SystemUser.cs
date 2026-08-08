using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("SystemUser")]
public partial class SystemUser
{
    [Key]
    public int SystemUserId { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(100)]
    public string? UserName { get; set; }

    [StringLength(100)]
    public string? Password { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    public int UserType { get; set; }

    public bool LoginStatus { get; set; }

    public int Status { get; set; }

    public int? UserRoleId { get; set; }

    public int? SystemUserTypeId { get; set; }

    public int? OperatorId { get; set; }

    public int CultureId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    [StringLength(200)]
    public string? TimeZone { get; set; }

    [ForeignKey("OperatorId")]
    [InverseProperty("SystemUsers")]
    public virtual OperatorMaster? Operator { get; set; }

    [InverseProperty("SystemUser")]
    public virtual ICollection<SystemUserForgotPasswordToken> SystemUserForgotPasswordTokens { get; set; } = new List<SystemUserForgotPasswordToken>();

    [ForeignKey("SystemUserTypeId")]
    [InverseProperty("SystemUsers")]
    public virtual SystemUserType? SystemUserType { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserCheckinHistory> UserCheckinHistories { get; set; } = new List<UserCheckinHistory>();

    [ForeignKey("UserRoleId")]
    [InverseProperty("SystemUsers")]
    public virtual UserRole? UserRole { get; set; }
}
