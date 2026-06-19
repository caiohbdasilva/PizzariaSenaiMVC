using System.Collections.Generic;
using System.Threading.Tasks;
using PizzariaSenaiMVC.Models;

namespace PizzariaSenaiMVC.Interfaces
{
    /// <summary>
    /// Contrato do Service de Pizza. Diferente de IPizzaRepository (que só
    /// sabe "como" ler/escrever no banco), esta interface representa as
    /// operações de NEGÓCIO disponíveis sobre o produto Pizza — incluindo
    /// validações que vão além do simples "salvar os dados que vieram".
    /// </summary>
    public interface IPizzaService
    {
        Task<List<Pizza>> ListarTodasAsync();
        Task<Pizza?> BuscarPorIdAsync(int id);

        /// <summary>
        /// Tenta cadastrar uma nova pizza. Retorna uma lista de mensagens de
        /// erro de NEGÓCIO (vazia se tudo certo). Note que isso é diferente
        /// da validação de formulário (ModelState/[Required]/[Range]), que
        /// já acontece antes, no Controller — aqui são regras que dependem
        /// de consultar o próprio banco (ex.: "já existe uma pizza com esse nome?").
        /// </summary>
        Task<List<string>> CadastrarAsync(Pizza pizza);

        /// <summary>
        /// Tenta atualizar uma pizza existente, aplicando as mesmas regras
        /// de negócio do cadastro.
        /// </summary>
        Task<List<string>> AtualizarAsync(Pizza pizza);

        Task ExcluirAsync(int id);
    }
}
