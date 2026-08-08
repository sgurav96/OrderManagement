using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class SiteTaxis
{
    [Key]
    public int SiteTaxesId { get; set; }

    public int? SiteId { get; set; }

    public int? TaxId { get; set; }

    public int? SrNo { get; set; }

    public int? ModifiedBy { get; set; }
}
