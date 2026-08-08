using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("ForgotPasswordToken")]
public partial class ForgotPasswordToken
{
    [Key]
    public Guid Token { get; set; }

    public int MerchantId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExpirationDateUtc { get; set; }
}
