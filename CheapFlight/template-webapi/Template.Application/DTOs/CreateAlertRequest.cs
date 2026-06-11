using System;
using System.ComponentModel.DataAnnotations;

namespace Template.Application.DTOs;

public class CreateAlertRequest
{
    [Required]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Origin must be a 3-letter IATA code.")]
    public string Origin { get; set; } = string.Empty; // <-- ADD INITIALIZER

    [Required]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Destination must be a 3-letter IATA code.")]
    public string Destination { get; set; } = string.Empty; // <-- ADD INITIALIZER

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price threshold must be a positive value.")]
    public decimal PriceThreshold { get; set; }

    [Required]
    public DateTime DepartureDate { get; set; }
}