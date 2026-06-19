using Microsoft.EntityFrameworkCore;
using PizzariaSenaiMVC.Models;

namespace PizzariaSenaiMVC.Contexts
{
    /// <summary>
    /// Classe de Contexto do Entity Framework Core. Representa a sessão com o
    /// banco de dados "bdpizzaria" e expõe os DbSets usados para consultar e
    /// salvar as entidades através de LINQ (sem escrever SQL manualmente).
    ///
    /// IMPORTANTE: este projeto NÃO usa Migrations (o banco já existe e foi
    /// criado manualmente pelo script Database/bdpizzaria_sqlserver.sql).
    /// Por isso, o método OnModelCreating abaixo apenas informa ao EF Core
    /// como mapear as entidades para as tabelas/colunas JÁ EXISTENTES no
    /// banco, em vez de deixar o EF Core gerar/migrar o schema.
    /// </summary>
    public class PizzariaContext : DbContext
    {
        public PizzariaContext(DbContextOptions<PizzariaContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet de Pizza: é através dele que os Repositories fazem consultas
        /// LINQ (ex: _context.Pizzas.ToListAsync()) que o EF Core traduz para SQL
        /// por trás dos panos.
        ///
        /// O "= null!" abaixo não significa que esta propriedade pode ser nula
        /// de fato: é apenas para informar ao compilador (com Nullable Reference
        /// Types habilitado) que o EF Core sempre inicializa este DbSet
        /// internamente, mesmo que o compilador não tenha como "ver" isso.
        /// Esta é a prática recomendada pela documentação oficial do EF Core.
        /// </summary>
        public DbSet<Pizza> Pizzas { get; set; } = null!;

        /// <summary>
        /// Configurações finas de mapeamento, usadas quando os atributos
        /// [Table]/[Column] na própria classe Model (Data Annotations) não
        /// são suficientes. Aqui é só um reforço/documentação do mapeamento,
        /// já que Pizza.cs já declara [Table("pizza")] e [Column("...")].
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pizza>(entidade =>
            {
                entidade.ToTable("pizza");
                entidade.HasKey(p => p.IdPizza);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
