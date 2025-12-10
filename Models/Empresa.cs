using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiEmpresas.Models{
public class Empresa{
    //Declarando como Chave Primária
    //JsonIgnore para ignorar id na entrada de dados pois será gerado automaticamente
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    [Key] 
     public int id { get; set; }

    //Campos obrigatórios e validando se os dados estão sendo colocados corretamente 
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
    public string nome { get; set; }

    [Required(ErrorMessage = "O CNPJ é obrigatório.")]
    [StringLength(18, ErrorMessage = "O CNPJ não pode exceder 18 caracteres.")]
    public string cnpj { get; set; }

    [Required(ErrorMessage = "O endereço é obrigatório.")]
    [StringLength(200)]
     public string endereco { get; set; }

    //Cada empresa terá uma lista de funcionarios
     public List<Funcionario> Funcionarios { get; set; } = new List<Funcionario>();
    }
}