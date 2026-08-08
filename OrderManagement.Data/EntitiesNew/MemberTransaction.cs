using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class MemberTransaction
{
    [Key]
    public int MemberTransactionId { get; set; }

    public int MemberId { get; set; }

    [Column("CCTransactionId")]
    [StringLength(50)]
    [Unicode(false)]
    public string? CctransactionId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CardBrand { get; set; }

    public string? ResponseXml { get; set; }

    public int Status { get; set; }

    public int PaymentMode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChequeNumber { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    public int CreatedBy { get; set; }

    [Column("DateCreatedUTC", TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column("DateChangedUTC", TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    [ForeignKey("MemberId")]
    [InverseProperty("MemberTransactions")]
    public virtual ResidentMember Member { get; set; } = null!;
}
