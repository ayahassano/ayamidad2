using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Models;

public partial class Payment
{
    [Key]
    public int Id { get; set; }

    public int BillId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentDate { get; set; }

    [ForeignKey("BillId")]
    [InverseProperty("Payments")]
    public virtual Bill Bill { get; set; } = null!;
}
