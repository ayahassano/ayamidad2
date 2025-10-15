using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Models;

public partial class ServicePlan
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string PlanName { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    public int SpeedMbps { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("ServicePlan")]
    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
