using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("InvoiceTax")]
public partial class InvoiceTax
{
    [Key]
    public long InvoiceTaxId { get; set; }

    public long InvoiceDetailId { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TaxPercentage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TaxName { get; set; } = null!;
}
