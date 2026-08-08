using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("VehicleColor")]
public partial class VehicleColor
{
    [Key]
    public int ColorId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;
}
