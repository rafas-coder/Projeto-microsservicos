using Microsoft.OpenApi.MicrosoftExtensions;
using ProjetoMicrosservicos.ProductApi.Models;
using System.ComponentModel.DataAnnotations;

namespace ProjetoMicrosservicos.ProductApi.DTOs;

public class CategoryDTO
{
    public int CategoryId { get; set; }
    [Required(ErrorMessage = "The Name is required")]
    [MinLength(3)]
    [MaxLength(100)]
    public string? Name { get; set; }
    public ICollection<Product>? Products { get; set; }
}
