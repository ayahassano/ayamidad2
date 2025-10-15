using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Models;

public partial class Subscription
{
    [Key]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int ServicePlanId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    [ForeignKey("CustomerId")]
    [InverseProperty("Subscriptions")]
    public virtual Customer Customer { get; set; } = null!;

    [ForeignKey("ServicePlanId")]
    [InverseProperty("Subscriptions")]
    public virtual ServicePlan ServicePlan { get; set; } = null!;
}
