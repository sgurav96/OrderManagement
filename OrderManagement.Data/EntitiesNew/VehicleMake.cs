using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("VehicleMake")]
public partial class VehicleMake
{
    [Key]
    public int MakeId { get; set; }

    [StringLength(100)]
    public string Make { get; set; } = null!;

    public bool Status { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateCreatedUtc { get; set; }

    [InverseProperty("Make")]
    public virtual ICollection<VehicleModel> VehicleModels { get; set; } = new List<VehicleModel>();
}
