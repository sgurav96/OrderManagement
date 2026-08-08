using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Discount")]
public partial class Discount
{
    [Key]
    public int DiscountId { get; set; }

    public int OperatorId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Description { get; set; } = null!;

    public int? ValidationFlag { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Value { get; set; }

    public int UserCreated { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    public int? UserModified { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateModifiedUtc { get; set; }

    public bool Active { get; set; }

    public int ValidationType { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal FaceValue { get; set; }

    public int TariffId { get; set; }

    [InverseProperty("Validation")]
    public virtual ICollection<ValidationSticker> ValidationStickers { get; set; } = new List<ValidationSticker>();
}
