using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Index("MerchantId", "SiteId", Name = "MerchantSites_MerchantId_SiteId")]
public partial class MerchantSite
{
    [Key]
    public int MerchantSiteId { get; set; }

    public int MerchantId { get; set; }

    public int SiteId { get; set; }
}
