using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("SiteMaster")]
public partial class SiteMaster
{
    [Key]
    public int SiteId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? City { get; set; }

    public int? State { get; set; }

    public int? Country { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    public int OperatorId { get; set; }

    public int? ProviderId { get; set; }

    [Column("MerchantConfigurationXML")]
    public string? MerchantConfigurationXml { get; set; }

    [StringLength(200)]
    public string? TimeZoneId { get; set; }

    public int? CurrencyId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Prefix { get; set; }

    public bool? ServicePointFlag { get; set; }

    public int? PurchaseType { get; set; }

    public bool? AlwaysPrintReceipt { get; set; }

    [Column("SMSPhoneNumber")]
    [StringLength(50)]
    public string? SmsphoneNumber { get; set; }

    [Column("AllowVIN")]
    public bool? AllowVin { get; set; }

    public bool? AllowMultipleDiscount { get; set; }

    public int? DiscountCount { get; set; }

    public int TicketOperation { get; set; }

    public int? DayDefinition { get; set; }

    public int TicketLength { get; set; }

    public int? TicketSpecificationType { get; set; }

    [Column("VINLength")]
    public int? Vinlength { get; set; }

    public bool? TaxApplicable { get; set; }

    public int? TaxType { get; set; }

    public int? PaymentMode { get; set; }

    public int? TaxCalcType { get; set; }

    public int? UserModified { get; set; }

    public int? CommunicationSiteId { get; set; }

    public int? GracePeriod { get; set; }

    public bool Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateCreatedUtc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public bool ShiftApplicable { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CarParkId { get; set; }

    [Column("WpsAPIUrl")]
    [StringLength(1000)]
    public string? WpsApiurl { get; set; }

    [Column("WpsAPIUserName")]
    [StringLength(50)]
    public string? WpsApiuserName { get; set; }

    [Column("WpsAPIPassword")]
    [StringLength(100)]
    public string? WpsApipassword { get; set; }

    [StringLength(50)]
    public string? WpsCarParkNumber { get; set; }

    [StringLength(50)]
    public string? WpsSystemNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PrinterType { get; set; }

    public int? SiteType { get; set; }

    public int? ServiceChargeType { get; set; }

    public double? ServiceCharge { get; set; }

    [InverseProperty("Site")]
    public virtual ICollection<EmailNotificationTemplate> EmailNotificationTemplates { get; set; } = new List<EmailNotificationTemplate>();

    [InverseProperty("Site")]
    public virtual ICollection<SiteShift> SiteShifts { get; set; } = new List<SiteShift>();

    [InverseProperty("Site")]
    public virtual ICollection<TicketTemplate> TicketTemplates { get; set; } = new List<TicketTemplate>();
}
