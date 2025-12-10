using Microsoft.EntityFrameworkCore;
using ApiEmpresas.Models;

namespace ApiEmpresas.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Mapeamento das Entidades para o Banco de Dados
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        
       
    }
}