using Microsoft.AspNetCore.Mvc;
using PizzariaSenaiMVC.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PizzariaSenaiMVC.Controllers
{
    /// <summary>
    /// Controller responsável pela página institucional inicial da pizzaria
    /// (vitrine pública), correspondente ao arquivo home.html enviado.
    /// Busca os produtos cadastrados (através do Service) apenas para exibir
    /// alguns "destaques" na vitrine; a listagem completa fica a cargo do
    /// PizzaController.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IPizzaService _pizzaService;

        public HomeController(IPizzaService pizzaService)
        {
            _pizzaService = pizzaService;
        }

        // GET: /  ou  /Home/Index
        public async Task<IActionResult> Index()
        {
            var todasAsPizzas = await _pizzaService.ListarTodasAsync();
            var pizzasDisponiveis = todasAsPizzas.Where(p => p.Disponivel).ToList();

            return View(pizzasDisponiveis);
        }

        // GET: /Home/Erro
        // Página simples de erro, usada pelo middleware de tratamento de exceções em produção.
        public IActionResult Erro()
        {
            return View();
        }
    }
}
