using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("WPSPaymentData")]
public partial class WpspaymentDatum
{
    [Key]
    public long Id { get; set; }

    [Column("WPSTransactionId")]
    public long? WpstransactionId { get; set; }

    [Column("CCTransactionId")]
    [StringLength(50)]
    public string? CctransactionId { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    public string? Response { get; set; }
}
