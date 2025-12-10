// DTO usado para retornar informações básicas da empresa
// Usadas na operações como GET
public class EmpresaResponseDto{
    public int id { get; set; }
    public string nome { get; set; }
    public string cnpj { get; set; }
    public string endereco { get; set; }
}