using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Culture")]
public partial class Culture
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string? Language { get; set; }

    [Column("Culture")]
    [StringLength(20)]
    public string? Culture1 { get; set; }

    [StringLength(100)]
    public string? Code { get; set; }

    public int? OperatorUse { get; set; }

    public int? CustomerUse { get; set; }
}
