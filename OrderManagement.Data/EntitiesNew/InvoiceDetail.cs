using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class InvoiceDetail
{
    [Key]
    public long InvoiceDetailId { get; set; }

    public long InvoiceSummaryId { get; set; }

    public long InvoiceNo { get; set; }

    public int SiteId { get; set; }

    public int MemberId { get; set; }

    public int VehicleId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TicketNumber { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string LicensePlate { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime InvoiceFromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InvoiceToDate { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal BaseAmount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal TotalAmount { get; set; }

    public int Status { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal PaidAmount { get; set; }
}
