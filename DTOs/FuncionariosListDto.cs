using System.ComponentModel.DataAnnotations;
//Dto usado para salvar vários funcionários de uma vez
public class FuncionariosListDto
{
    [Required]
    public List<FuncionarioCreateDto> Funcionarios { get; set; } = new();
}