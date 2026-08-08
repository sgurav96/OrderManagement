using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Transaction")]
[Index("SiteId", "ServicePointId", Name = "Transaction_SiteId_ServicePointId")]
[Index("SiteId", "TicketId", Name = "Transaction_SiteId_TicketId")]
[Index("SiteId", "TicketId", "Status", Name = "Transaction_SiteId_TicketId_Status")]
[Index("TransactionId", "Status", Name = "Transaction_TransactionId_Status")]
public partial class Transaction
{
    [Key]
    public long TransactionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TicketId { get; set; } = null!;

    public int SiteId { get; set; }

    [Column("VIN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Vin { get; set; }

    public int UserId { get; set; }

    public int? TicketTypeId { get; set; }

    public int? TariffId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VehicleMake { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Model { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Color { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? VehicleNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeviceId { get; set; }

    public int? ServicePointId { get; set; }

    public int Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    [Column("StartDateUTC", TypeName = "datetime")]
    public DateTime? StartDateUtc { get; set; }

    [Column("EndDateUTC", TypeName = "datetime")]
    public DateTime? EndDateUtc { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal NetAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalTax { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Refund { get; set; }

    public long? ReceiptNumber { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? OnlineDiscount { get; set; }

    [StringLength(50)]
    public string? AppVersion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SpaceNumber { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalDiscount { get; set; }

    public int? ShiftId { get; set; }

    public int? UserShiftSessionId { get; set; }

    public long PaymentId { get; set; }

    public int ValidationStickerId { get; set; }

    public int ResidentId { get; set; }

    public bool TransactionBasedBilling { get; set; }

    public long InvoiceSummaryId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VehicleState { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PhoneNumber { get; set; }

    [StringLength(100)]
    public string? CustomerName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpectedReturnDate { get; set; }

    [InverseProperty("Transaction")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
