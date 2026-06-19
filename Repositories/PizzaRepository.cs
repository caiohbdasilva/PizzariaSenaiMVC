using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PizzariaSenaiMVC.Contexts;
using PizzariaSenaiMVC.Interfaces;
using PizzariaSenaiMVC.Models;

namespace PizzariaSenaiMVC.Repositories
{
    /// <summary>
    /// Implementação da camada de acesso a dados do produto Pizza, usando
    /// Entity Framework Core. Em vez de escrever SQL manualmente (como na
    /// versão anterior com Microsoft.Data.SqlClient), aqui usamos LINQ sobre
    /// o DbSet&lt;Pizza&gt; exposto pelo PizzariaContext; o EF Core traduz essas
    /// consultas para SQL por trás dos panos.
    ///
    /// Esta classe é responsável SOMENTE por "como" buscar/salvar no banco.
    /// Ela não conhece nem aplica regras de negócio — isso é trabalho da
    /// camada Services/PizzaService.cs, que chama este Repository.
    /// </summary>
    public class PizzaRepository : IPizzaRepository
    {
        private readonly PizzariaContext _context;

        public PizzaRepository(PizzariaContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retorna todos os produtos cadastrados, ordenados pelo nome.
        ///
        /// Usa AsNoTracking() porque esta consulta é "somente leitura": os
        /// objetos retornados aqui não serão modificados e salvos de volta
        /// nesta mesma operação. Isso evita um erro real do EF Core: se esta
        /// lista for usada (por exemplo, pelo Service, para checar nome
        /// duplicado) na MESMA requisição em que depois se chama
        /// AtualizarAsync(pizza) com uma instância diferente mas de mesmo Id,
        /// o EF Core lançaria "InvalidOperationException: cannot be tracked
        /// because another instance with the same key value is already being
        /// tracked". AsNoTracking() evita que o EF Core "lembre" dessas
        /// entidades, prevenindo o conflito.
        /// </summary>
        public async Task<List<Pizza>> ListarTodasAsync()
        {
            return await _context.Pizzas
                .AsNoTracking()
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        /// <summary>
        /// Busca um único produto pelo seu identificador.
        /// FindAsync é otimizado pelo EF Core para buscas por chave primária
        /// (verifica primeiro se a entidade já está rastreada em memória,
        /// antes de consultar o banco).
        /// </summary>
        public async Task<Pizza?> BuscarPorIdAsync(int id)
        {
            return await _context.Pizzas.FindAsync(id);
        }

        /// <summary>
        /// Insere um novo produto no banco de dados (operação "Create" do CRUD).
        /// </summary>
        public async Task InserirAsync(Pizza pizza)
        {
            _context.Pizzas.Add(pizza);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Atualiza um produto já existente no banco de dados ("Update" do CRUD).
        /// </summary>
        public async Task AtualizarAsync(Pizza pizza)
        {
            _context.Pizzas.Update(pizza);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Remove um produto do banco de dados ("Delete" do CRUD).
        /// </summary>
        public async Task ExcluirAsync(int id)
        {
            Pizza? pizza = await _context.Pizzas.FindAsync(id);

            if (pizza != null)
            {
                _context.Pizzas.Remove(pizza);
                await _context.SaveChangesAsync();
            }
        }
    }
}
