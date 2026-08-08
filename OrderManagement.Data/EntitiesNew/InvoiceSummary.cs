using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("InvoiceSummary")]
public partial class InvoiceSummary
{
    [Key]
    public long InvoiceSummaryId { get; set; }

    public long InvoiceNo { get; set; }

    public int OperatorId { get; set; }

    public int SiteId { get; set; }

    public int ResidentId { get; set; }

    public int InvoiceType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InvoiceFromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InvoiceToDate { get; set; }

    public int Status { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal BaseAmount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal PaidAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime BillDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DueDate { get; set; }

    public int GracePeriod { get; set; }

    public int RegularInvoiceNo { get; set; }

    public bool IsLate { get; set; }

    public int TaxType { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal LateCharge { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal InterestPercentage { get; set; }

    public int ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }
}
