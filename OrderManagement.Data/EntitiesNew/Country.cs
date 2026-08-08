using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("Country")]
public partial class Country
{
    [Key]
    public int CountryId { get; set; }

    [Column("ISDCode")]
    [StringLength(20)]
    public string? Isdcode { get; set; }

    [StringLength(100)]
    public string? CountryName { get; set; }

    [Column("ISO2_alpha")]
    [StringLength(50)]
    public string? Iso2Alpha { get; set; }

    public bool? Status { get; set; }

    public bool? ShowStates { get; set; }
}
