using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class State
{
    [Key]
    public int StateId { get; set; }

    [StringLength(3)]
    public string? StateCode { get; set; }

    [StringLength(20)]
    public string? StateAbbreviation { get; set; }

    [StringLength(50)]
    public string? StateName { get; set; }

    public int? CountryId { get; set; }
}
