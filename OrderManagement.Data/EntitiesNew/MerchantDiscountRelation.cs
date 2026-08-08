using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("MerchantDiscountRelation")]
public partial class MerchantDiscountRelation
{
    [Key]
    public int MerchantDiscountId { get; set; }

    public int MerchantId { get; set; }

    public int DiscountId { get; set; }
}
