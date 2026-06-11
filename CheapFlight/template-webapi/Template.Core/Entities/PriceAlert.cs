using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Template.Core.Entities;

public class PriceAlert
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Foreign key to the User who owns this alert
    public Guid UserId { get; set; }

    // Navigation property back to the User
    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!; // <-- ADD INITIALIZER

    [Required]
    [StringLength(3)] // IATA codes are 3 letters
    public string Origin { get; set; } = string.Empty; // <-- ADD INITIALIZER

    [Required]
    [StringLength(3)] // IATA codes are 3 letters
    public string Destination { get; set; } = string.Empty; // <-- ADD INITIALIZER

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PriceThreshold { get; set; }

    [Required]
    public DateTime DepartureDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}