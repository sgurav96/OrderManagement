using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("InvoicePayment")]
public partial class InvoicePayment
{
    [Key]
    public long InvoicePaymentId { get; set; }

    public int? ResidentId { get; set; }

    public int? PayMode { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? PaymentDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChequeNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardBrand { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AuthKey { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BatchNumber { get; set; }

    public long? TransactionId { get; set; }

    public int? Status { get; set; }

    public int? OperatorId { get; set; }

    public int? UserId { get; set; }

    [Unicode(false)]
    public string? GatewayResponse { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? GatewayResponseCode { get; set; }
}
