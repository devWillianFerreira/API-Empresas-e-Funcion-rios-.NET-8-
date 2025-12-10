using Microsoft.AspNetCore.Mvc;
using ApiEmpresas.Data;
using ApiEmpresas.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

[Route("api/[controller]")]
[ApiController]
public class FuncionarioController : ControllerBase{
    private readonly ApplicationDbContext _context;

    public FuncionarioController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Buscando todos os funcionários
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FuncionarioResponseDto>>> GetFuncionarios(){
    try{
    //Buscando todos os funcionários e fazendo um join com empresa
    var funcionarios = await _context.Funcionarios
    .Include(f => f.empresa)
    .ToListAsync();

    if (funcionarios.Count == 0)
        return NotFound("Nenhum funcionário encontrado.");
            
    // Convertendo cada funcionário para o DTO de resposta
    var result = funcionarios.Select(f => new FuncionarioResponseDto{
        id = f.id,
        nome = f.nome,
        cargo = f.cargo,
        idade = f.idade,
        empresaId = f.empresaId,

    //Valida se o usuário tem empresa vinculada. Se caso tiver, envia os dados ao dto response de empresa
    empresa = f.empresa == null ? null : new EmpresaResponseDto{
        id = f.empresa.id,
        nome = f.empresa.nome,
        cnpj = f.empresa.cnpj,
        endereco = f.empresa.endereco
    }
});

    return Ok(result);
}
    catch (Exception ex){
        return StatusCode(500, $"Erro ao obter funcionários: {ex.Message}");
    }
}

    //Buscando por funcionário especifico
    [HttpGet("{id}")]
    public async Task<ActionResult<FuncionarioResponseDto>> GetFuncionario(int id){
    try{
    //Buscando funcionario especifica com FirstOrDefaultAsync e fazendo um join com empresa vinculada
    var f = await _context.Funcionarios
    .Include(f => f.empresa)
    .FirstOrDefaultAsync(f => f.id == id);

    if (f == null)
        return NotFound("Funcionário não encontrado.");

    //Enviando os dados do banco para o dto de resposta
    return new FuncionarioResponseDto{
        id = f.id,
        nome = f.nome,
        cargo = f.cargo,
        idade = f.idade,
        empresaId = f.empresaId,

        //Valida se o usuário tem empresa vinculada. Se caso tiver, envia os dados ao dto response de empresa
        empresa = f.empresa == null ? null : new EmpresaResponseDto{
            id = f.empresa.id,
            nome = f.empresa.nome,
            cnpj = f.empresa.cnpj,
            endereco = f.empresa.endereco
        }
    };
}
    catch (Exception ex){
        return StatusCode(500, $"Erro ao buscar funcionário: {ex.Message}");
    }
}

    // Criando um ou vários funcionário
   [HttpPost]
    public async Task<ActionResult> PostFuncionario([FromBody] FuncionariosListDto request){
    try{

    // Validação do DTO
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var funcionariosCriados = new List<Funcionario>();

    //Mapeando cada funcionário enviado
    foreach (var dto in request.Funcionarios){

    // Verificando se a empresa existe
    var empresaExiste = await _context.Empresas.AnyAsync(e => e.id == dto.empresaId);
    if (!empresaExiste)
        return BadRequest($"A empresaId {dto.empresaId} não existe.");

    //Criando um objeto para cada funcionario e recebendo os dados do dto 
    var funcionario = new Funcionario{
    nome = dto.nome,
    cargo = dto.cargo,
    idade = dto.idade,
    empresaId = dto.empresaId
    };

    //Adicionando cada objeto na lista
    funcionariosCriados.Add(funcionario);
}
    //Adicionando no banco todos os funcionários de uma vez
    _context.Funcionarios.AddRange(funcionariosCriados);
    await _context.SaveChangesAsync();

    return Ok("Funcionário(s) criado(s) com sucesso!");
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Erro ao criar funcionário(s): {ex.Message}");
    }
}

    // Atualizando funcionário
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFuncionario(int id, FuncionarioCreateDto dto){
    try{
    //Verificando se o funcionário existe com o id
    var funcionario = await _context.Funcionarios.FindAsync(id);
    if (funcionario == null)
        return NotFound("Funcionário não encontrado.");

    // Validação dos campos obrigatórios do model
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    //Verificando se a empresa é existente
    var empresaExiste = await _context.Empresas.AnyAsync(e => e.id == dto.empresaId);
    if (!empresaExiste)
        return BadRequest("A empresaId informada para atualizar não existe.");

    //Recendo os dados que estão vindo do dto funcionario create
    funcionario.nome = dto.nome;
    funcionario.cargo = dto.cargo;
    funcionario.idade = dto.idade;
    funcionario.empresaId = dto.empresaId;
    //Salvando mudanças
    await _context.SaveChangesAsync();

    return Ok("Funcionário atualizado com sucesso.");
}
    catch (Exception ex){
        return StatusCode(500, $"Erro ao atualizar funcionário: {ex.Message}");
    }
}

    //Deletando funcionário por id
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFuncionario(int id){
    try{
    //Verificando se o funcionário existe com o id
    var funcionario = await _context.Funcionarios.FindAsync(id);
    if (funcionario == null)
        return NotFound("Funcionário não encontrado.");

    //Removendo usuário e atualizando o banco de dados
    _context.Funcionarios.Remove(funcionario);
    await _context.SaveChangesAsync();

    return Ok("Funcionário removido com sucesso.");
}
    catch (Exception ex){
        return StatusCode(500, $"Erro ao remover funcionário: {ex.Message}");
        }
    }
}
