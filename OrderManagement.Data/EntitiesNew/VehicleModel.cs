using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("VehicleModel")]
public partial class VehicleModel
{
    [Key]
    public int ModelId { get; set; }

    public int MakeId { get; set; }

    [StringLength(100)]
    public string Model { get; set; } = null!;

    public bool Status { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    [ForeignKey("MakeId")]
    [InverseProperty("VehicleModels")]
    public virtual VehicleMake Make { get; set; } = null!;
}
