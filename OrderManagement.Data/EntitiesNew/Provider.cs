using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Provider")]
public partial class Provider
{
    [Key]
    [Column("ProviderID")]
    public int ProviderId { get; set; }

    [StringLength(100)]
    public string? ProviderName { get; set; }

    public string? MerchantConfigurationTemplate { get; set; }
}
