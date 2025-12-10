using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiEmpresas.Models{
    public class Funcionario{
    //JsonIgnore para ignorar id na entrada de dados pois será gerado automaticamente
    //Declarando como Chave Primária
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    [Key] 
    public int id { get; set; }

    //Campos obrigatórios e validando se os dados estão sendo colocados corretamente 
    [Required(ErrorMessage = "O nome do funcionário é obrigatório.")]
    [StringLength(100)]
    public string nome { get; set; }

    [Required(ErrorMessage = "O cargo é obrigatório.")]
    public string cargo { get; set; }

    [Required(ErrorMessage = "A idade do funcionário é obrigatória.")]
    [Range(18, 99, ErrorMessage = "A idade deve estar entre 18 e 99 anos.")]    
    public int idade { get; set; }

    // Chave estrangeira
    [Required]
    public int empresaId { get; set; }
    //Recebendo os dados da empresda onde o funcionário é contratado
    public Empresa? empresa { get; set; }
    }
}