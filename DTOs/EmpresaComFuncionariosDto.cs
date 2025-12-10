// DTO usado para mostrar um empresa especifica com os funcionários vinculados
public class EmpresaComFuncionariosDto{
    public int id { get; set; }
    public string nome { get; set; }
    public string cnpj { get; set; }
    public string endereco { get; set; }

    public List<FuncionarioResponseDto> funcionarios { get; set; }
}