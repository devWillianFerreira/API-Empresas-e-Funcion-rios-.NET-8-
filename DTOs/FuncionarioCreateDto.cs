using System.ComponentModel.DataAnnotations;

// DTO usado para criação e atualização de funcionários.
public class FuncionarioCreateDto
{
    [Required(ErrorMessage = "O nome do funcionário é obrigatório.")]
    [StringLength(100)]
    public string nome { get; set; }

    [Required(ErrorMessage = "O cargo é obrigatório.")]
    public string cargo { get; set; }

    [Required(ErrorMessage = "A idade do funcionário é obrigatória.")]
    [Range(18, 99, ErrorMessage = "A idade deve estar entre 18 e 99 anos.")]
    public int idade { get; set; }

    [Required(ErrorMessage = "O ID da empresa é obrigatório.")]
    public int empresaId { get; set; }
}