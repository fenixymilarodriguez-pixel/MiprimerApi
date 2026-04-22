using System.ComponentModel.DataAnnotations;

namespace MiPrimerAPI.DTOs;

public class ProductCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }
}
