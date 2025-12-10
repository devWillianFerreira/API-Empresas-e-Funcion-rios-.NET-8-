// DTO usado para retornar os dados completos de um funcionário,
public class FuncionarioResponseDto{
    public int id { get; set; }
    public string nome { get; set; }
    public string cargo { get; set; }
    public int idade { get; set; }
    public int empresaId { get; set; }

    // Empresa simplificada no DTO
    public EmpresaResponseDto empresa { get; set; }
}