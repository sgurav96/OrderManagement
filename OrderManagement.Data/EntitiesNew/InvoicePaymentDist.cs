using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("InvoicePaymentDist")]
public partial class InvoicePaymentDist
{
    [Key]
    public long InvoicePaymentDistId { get; set; }

    public long InvoicePaymentId { get; set; }

    public long InvoiceNo { get; set; }

    public int SiteId { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? AmountPaid { get; set; }
}
