using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Models;

public partial class Hardware
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string SerialNumber { get; set; } = null!;

    public DateOnly DeliveryDate { get; set; }

    public int CustomerId { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Hardwares")]
    public virtual Customer Customer { get; set; } = null!;
}
