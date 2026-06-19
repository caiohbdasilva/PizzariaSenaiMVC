using System.Collections.Generic;
using System.Threading.Tasks;
using PizzariaSenaiMVC.Models;

namespace PizzariaSenaiMVC.Interfaces
{
    /// <summary>
    /// Contrato (interface) que define as operações de persistência
    /// disponíveis para o produto Pizza. Implementada por
    /// Repositories/PizzaRepository.cs.
    ///
    /// Os métodos são assíncronos (Task/async) porque é o padrão idiomático
    /// do Entity Framework Core: toda operação que acessa o banco (consultar,
    /// salvar) deveria ser "awaited", para não bloquear a thread enquanto
    /// espera a resposta do SQL Server.
    /// </summary>
    public interface IPizzaRepository
    {
        Task<List<Pizza>> ListarTodasAsync();
        Task<Pizza?> BuscarPorIdAsync(int id);
        Task InserirAsync(Pizza pizza);
        Task AtualizarAsync(Pizza pizza);
        Task ExcluirAsync(int id);
    }
}
