using System.ComponentModel.DataAnnotations;

namespace FluxoCaixa.OCDS.Application.DTOs;

public class CategoryCreateDTO
{
    [MinLength(3, ErrorMessage = "Tamanho do título menor que o tamanho mínimo permitido (3 caracteres).")]
    [MaxLength(20, ErrorMessage = "Tamanho do título excede o tamanho máximo permitido (20 caracteres).")]
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Title { get; set; } = string.Empty;
}