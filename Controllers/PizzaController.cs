using Microsoft.AspNetCore.Mvc;
using PizzariaSenaiMVC.Interfaces;
using PizzariaSenaiMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PizzariaSenaiMVC.Controllers
{
    /// <summary>
    /// Controller principal do trabalho: implementa o CRUD do Produto (Pizza).
    ///
    /// Atende diretamente aos requisitos do enunciado:
    ///   - "formulário para cadastro de produtos"      -> Cadastrar() [GET/POST]
    ///   - "tela para listagem dos produtos cadastrados" -> Index()
    ///   - "armazenamento e recuperação das informações" -> via IPizzaService -> IPizzaRepository
    ///
    /// O Controller NÃO acessa o Repository diretamente: ele conversa apenas
    /// com o IPizzaService, que aplica as regras de negócio antes de decidir
    /// se manda (ou não) o Repository gravar no banco. Essa é a cadeia
    /// completa de responsabilidades:
    ///
    ///   PizzaController -> IPizzaService -> IPizzaRepository -> PizzariaContext (EF Core) -> Banco
    /// </summary>
    public class PizzaController : Controller
    {
        private readonly IPizzaService _pizzaService;

        public PizzaController(IPizzaService pizzaService)
        {
            _pizzaService = pizzaService;
        }

        /// <summary>
        /// GET: /Pizza ou /Pizza/Index
        /// Tela de LISTAGEM dos produtos cadastrados (requisito do enunciado).
        /// </summary>
        public async Task<IActionResult> Index()
        {
            List<Pizza> pizzas = await _pizzaService.ListarTodasAsync();
            return View(pizzas);
        }

        /// <summary>
        /// GET: /Pizza/Cadastrar
        /// Exibe o FORMULÁRIO de cadastro de produtos (requisito do enunciado).
        /// </summary>
        public IActionResult Cadastrar()
        {
            return View(new Pizza());
        }

        /// <summary>
        /// POST: /Pizza/Cadastrar
        /// Recebe os dados do formulário, valida as regras de negócio através
        /// do Service e, se tudo estiver certo, persiste o novo produto.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(Pizza pizza)
        {
            if (!ModelState.IsValid)
            {
                // Validação de FORMULÁRIO falhou (campos obrigatórios, faixas
                // de valor, etc. -- definidos via Data Annotations no Model).
                return View(pizza);
            }

            List<string> errosDeNegocio = await _pizzaService.CadastrarAsync(pizza);

            if (errosDeNegocio.Count > 0)
            {
                // Validação de NEGÓCIO falhou (ex.: nome duplicado). Estes
                // erros vêm do Service, não do Model, e são adicionados
                // manualmente ao ModelState para aparecerem no formulário.
                foreach (string erro in errosDeNegocio)
                {
                    ModelState.AddModelError(string.Empty, erro);
                }

                return View(pizza);
            }

            TempData["MensagemSucesso"] = $"Produto \"{pizza.Nome}\" cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// GET: /Pizza/Editar/5
        /// Carrega os dados de um produto existente para edição.
        /// </summary>
        public async Task<IActionResult> Editar(int id)
        {
            Pizza? pizza = await _pizzaService.BuscarPorIdAsync(id);

            if (pizza == null)
            {
                return NotFound();
            }

            return View(pizza);
        }

        /// <summary>
        /// POST: /Pizza/Editar/5
        /// Recebe os dados editados, valida as regras de negócio e atualiza
        /// o produto no banco.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Pizza pizza)
        {
            if (id != pizza.IdPizza)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(pizza);
            }

            List<string> errosDeNegocio = await _pizzaService.AtualizarAsync(pizza);

            if (errosDeNegocio.Count > 0)
            {
                foreach (string erro in errosDeNegocio)
                {
                    ModelState.AddModelError(string.Empty, erro);
                }

                return View(pizza);
            }

            TempData["MensagemSucesso"] = $"Produto \"{pizza.Nome}\" atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// GET: /Pizza/Excluir/5
        /// Exibe uma tela de confirmação antes de excluir o produto.
        /// </summary>
        public async Task<IActionResult> Excluir(int id)
        {
            Pizza? pizza = await _pizzaService.BuscarPorIdAsync(id);

            if (pizza == null)
            {
                return NotFound();
            }

            return View(pizza);
        }

        /// <summary>
        /// POST: /Pizza/Excluir/5
        /// Confirma e executa a exclusão do produto no banco de dados.
        /// </summary>
        [HttpPost, ActionName("Excluir")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirConfirmado(int id)
        {
            Pizza? pizza = await _pizzaService.BuscarPorIdAsync(id);

            if (pizza == null)
            {
                return NotFound();
            }

            await _pizzaService.ExcluirAsync(id);

            TempData["MensagemSucesso"] = $"Produto \"{pizza.Nome}\" excluído com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
