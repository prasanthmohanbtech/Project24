
using System.ComponentModel.DataAnnotations;

namespace Project24.Product.Api.Contracts.Requests;

public sealed record UpdateProductRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = "INR";

    [Required]
    public bool? IsActive { get; init; }
}
