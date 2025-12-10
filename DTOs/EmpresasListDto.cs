//Dto usado para salvar várias empresas de uma vez

using System.ComponentModel.DataAnnotations;

public class EmpresasListDto
{
    [Required]
    public List<EmpresaDto> Empresas { get; set; } = new();
}