using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

[Table("UnitParkingAssignment")]
public partial class UnitParkingAssignment
{
    [Key]
    public int UnitId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string UnitNo { get; set; } = null!;

    public int ParkingSpaces { get; set; }

    public int SiteId { get; set; }
}
