using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class ValidationSticker
{
    [Key]
    public int ValidationStickerId { get; set; }

    public int ValidationId { get; set; }

    [StringLength(50)]
    public string StickerNumber { get; set; } = null!;

    public int Status { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateChangedUtc { get; set; }

    public int MemberId { get; set; }

    [ForeignKey("MemberId")]
    [InverseProperty("ValidationStickers")]
    public virtual ResidentMember Member { get; set; } = null!;

    [ForeignKey("ValidationId")]
    [InverseProperty("ValidationStickers")]
    public virtual Discount Validation { get; set; } = null!;
}
