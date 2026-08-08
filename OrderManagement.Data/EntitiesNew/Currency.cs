using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Keyless]
[Table("Currency")]
public partial class Currency
{
    public int CurrencyId { get; set; }

    [StringLength(3)]
    public string CurrencyCode { get; set; } = null!;

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [StringLength(10)]
    public string? Symbol { get; set; }

    [StringLength(3)]
    public string? NumericCode { get; set; }

    public int? PositionFlag { get; set; }
}
