using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiEmpresas.Data;
using ApiEmpresas.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiEmpresas.Controllers{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EmpresasController : ControllerBase{
    private readonly ApplicationDbContext _context;

    public EmpresasController(ApplicationDbContext context){
        _context = context;
}

    //Buscando todas as empresas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmpresaResponseDto>>> GetEmpresas(){
    try{
    //Buscando todas as empresas de forma assincrona
    var empresas = await _context.Empresas
    .AsNoTracking()
    .ToListAsync();

    if (empresas.Count == 0)
    return NotFound("Nenhuma empresa encontrada.");
            
    //mapeia cada Empresa para EmpresaResponseDto colocando os campos necessários para retornar ao usuário
    var result = empresas.ConvertAll(e => new EmpresaResponseDto{
    id = e.id,
    nome = e.nome,
    cnpj = e.cnpj,
    endereco = e.endereco
    });
    return Ok(result);
    } catch (Exception ex){
    return StatusCode(500, $"Erro ao buscar todas as empresas: {ex.Message}");
    }
}

    //Buscando empresa por id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmpresa(int id){
    try{
    //Validando ID
    if (id < 0)
        return BadRequest("O ID informado é inválido.");

    //Buscando empresa especifica com FirstOrDefaultAsync e fazendo um join com os funcionários vinculados
    var empresa = await _context.Empresas
    .Include(e => e.Funcionarios)
    .FirstOrDefaultAsync(e => e.id == id);

    if (empresa == null)
        return NotFound("Empresa não encontrada.");

    //Criando um novo objeto do tipo EmpresaComFuncionariosDto
    var empresaDto = new EmpresaComFuncionariosDto{

    //Copiando os dados da empresa
    id = empresa.id,
    nome = empresa.nome,
    cnpj = empresa.cnpj,
    endereco = empresa.endereco,

    //Criando um lista e criando um dto para cada funcionário
    //Não coloquei empresa = f.empresa pois estava criando um loop
    funcionarios = empresa.Funcionarios.Select(f => new FuncionarioResponseDto{
        id = f.id,
        nome = f.nome,
        cargo = f.cargo,
        idade = f.idade,
        empresaId = f.empresaId 
        }).ToList()
    };

        return Ok(empresaDto);
    }
    catch (Exception ex){
        return StatusCode(500, $"Erro ao buscar empresa: {ex.Message}");
    }
}
    //Criando uma nova empresa
    [HttpPost]
    public async Task<IActionResult> CriarEmpresas([FromBody] EmpresasListDto request){
    try{
    // Validação do DTO
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var empresasCriadas = new List<Empresa>();

    // Mapeando cada empresa enviada
    foreach (var dto in request.Empresas){
    //Criando um objeto para cada empresa e recebendo os dados do dto
    var empresa = new Empresa{
        nome = dto.nome,
        cnpj = dto.cnpj,
        endereco = dto.endereco
    };
    //Colocando cada objeto na lista
    empresasCriadas.Add(empresa);
}

    //Adicionando no banco todos os funcionários de uma vez
    _context.Empresas.AddRange(empresasCriadas);
    await _context.SaveChangesAsync();

    return Ok("Empresa(s) cadastrada(s) com sucesso!");
}
    catch (Exception ex){
        return StatusCode(500, $"Erro ao criar empresa(s): {ex.Message}");
    }
}
    //Editando empresa existente
    [HttpPut("{id}")]
    public async Task<IActionResult> AtualizarEmpresa(int id, [FromBody] EmpresaDto dto){
    try{
    //Validando ID
    if (id < 0)
        return BadRequest("O ID informado é inválido.");

    //Buscando a empresa com base do id
    var empresa = await _context.Empresas.FindAsync(id);
    if (empresa == null)
        return NotFound("Empresa não encontrada.");

    // Validação dos campos obrigatórios do model
    if (!ModelState.IsValid)
         return BadRequest(ModelState);

    //Atribuindo os novos valores que estão vindo do dto
    empresa.nome = dto.nome;
    empresa.cnpj = dto.cnpj;
    empresa.endereco = dto.endereco;
        
    //Atualiza o Banco de dados
     await _context.SaveChangesAsync();

    return Ok("Empresa atualizada com sucesso.");
    }
    catch (Exception ex){
        return StatusCode(500, $"Erro ao atualizar empresa: {ex.Message}");
    }
}

    //Deletando a empresa por ID
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarEmpresa(int id){
    try{
    //Buscando a empresa com base do id
    var empresa = await _context.Empresas.FindAsync(id);

    if (empresa == null)
        return NotFound("Empresa não encontrada.");

    //Removendo e atualizando o banco de forma assincrona
    _context.Empresas.Remove(empresa);
    await _context.SaveChangesAsync();

     return Ok("Empresa removida com sucesso.");
    }
    catch (Exception ex){
        return StatusCode(500, $"Erro ao remover empresa: {ex.Message}");
    }
  }
 }
}