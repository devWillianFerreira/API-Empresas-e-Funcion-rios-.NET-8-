using System.ComponentModel.DataAnnotations;

// DTO usado para criação de uma nova empresa
// Contém apenas os campos que o usuário deve enviar no POST
public class EmpresaDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
    public string nome { get; set; }

    [Required(ErrorMessage = "O CNPJ é obrigatório.")]
    [StringLength(18, ErrorMessage = "O CNPJ não pode exceder 18 caracteres.")]
    public string cnpj { get; set; }

    [Required(ErrorMessage = "O endereço é obrigatório.")]
    [StringLength(200, ErrorMessage = "O endereço não pode exceder 200 caracteres.")]
    public string endereco { get; set; }
}