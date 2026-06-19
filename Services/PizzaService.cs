using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PizzariaSenaiMVC.Interfaces;
using PizzariaSenaiMVC.Models;

namespace PizzariaSenaiMVC.Services
{
    /// <summary>
    /// Camada de Serviço (regras de negócio) do produto Pizza.
    ///
    /// Diferença prática entre Service e Repository, usando este arquivo
    /// como exemplo:
    ///   - O Repository (Repositories/PizzaRepository.cs) SÓ SABE EXECUTAR
    ///     "salvar no banco" ou "buscar no banco". Ele não questiona nada.
    ///   - O Service (esta classe) SABE AS REGRAS DO NEGÓCIO e decide SE deve
    ///     mandar o Repository salvar. Por exemplo: antes de cadastrar uma
    ///     pizza, ele verifica se já não existe outra com o mesmo nome.
    ///     Se a regra falhar, o Repository nunca é chamado — o banco nem é
    ///     tocado.
    ///
    /// O PizzaController chama este Service (não o Repository diretamente).
    /// </summary>
    public class PizzaService : IPizzaService
    {
        private readonly IPizzaRepository _pizzaRepository;

        public PizzaService(IPizzaRepository pizzaRepository)
        {
            _pizzaRepository = pizzaRepository;
        }

        public async Task<List<Pizza>> ListarTodasAsync()
        {
            // Listar não tem regra de negócio especial: delega direto ao Repository.
            return await _pizzaRepository.ListarTodasAsync();
        }

        public async Task<Pizza?> BuscarPorIdAsync(int id)
        {
            return await _pizzaRepository.BuscarPorIdAsync(id);
        }

        public async Task<List<string>> CadastrarAsync(Pizza pizza)
        {
            List<string> erros = await ValidarRegrasDeNegocioAsync(pizza, idParaIgnorar: null);

            if (erros.Count > 0)
            {
                // Regra de negócio falhou: o Repository NUNCA é chamado,
                // então nada é gravado no banco.
                return erros;
            }

            await _pizzaRepository.InserirAsync(pizza);
            return erros; // lista vazia = sucesso
        }

        public async Task<List<string>> AtualizarAsync(Pizza pizza)
        {
            List<string> erros = await ValidarRegrasDeNegocioAsync(pizza, idParaIgnorar: pizza.IdPizza);

            if (erros.Count > 0)
            {
                return erros;
            }

            await _pizzaRepository.AtualizarAsync(pizza);
            return erros;
        }

        public async Task ExcluirAsync(int id)
        {
            // Exemplo de onde uma regra de negócio adicional poderia entrar:
            // "não permitir excluir uma pizza que está em algum pedido em
            // andamento". O sistema atual não tem tabela de pedidos, então
            // a exclusão é direta — mas é exatamente este o lugar onde essa
            // verificação entraria, se o sistema crescesse.
            await _pizzaRepository.ExcluirAsync(id);
        }

        /// <summary>
        /// Centraliza as regras de negócio do produto Pizza, usadas tanto no
        /// cadastro quanto na edição.
        ///
        /// Regras aplicadas:
        ///   1. O preço deve ser maior que zero (reforço de negócio; o Model
        ///      já valida isso via [Range], mas a regra de negócio "preço
        ///      precisa ser positivo" é importante o suficiente para não
        ///      depender só da anotação do formulário).
        ///   2. Não pode haver duas pizzas com o mesmo nome cadastradas
        ///      (regra que SÓ pode ser verificada consultando o banco —
        ///      por isso vive no Service, e não no Model).
        /// </summary>
        private async Task<List<string>> ValidarRegrasDeNegocioAsync(Pizza pizza, int? idParaIgnorar)
        {
            var erros = new List<string>();

            if (pizza.Preco <= 0)
            {
                erros.Add("O preço da pizza deve ser maior que zero.");
            }

            List<Pizza> todasAsPizzas = await _pizzaRepository.ListarTodasAsync();

            bool existeNomeDuplicado = todasAsPizzas.Any(p =>
                p.IdPizza != idParaIgnorar &&
                string.Equals(p.Nome.Trim(), pizza.Nome.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existeNomeDuplicado)
            {
                erros.Add($"Já existe um produto cadastrado com o nome \"{pizza.Nome}\".");
            }

            return erros;
        }
    }
}
