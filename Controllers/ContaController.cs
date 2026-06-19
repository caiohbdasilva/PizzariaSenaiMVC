using Microsoft.AspNetCore.Mvc;
using PizzariaSenaiMVC.Models;

namespace PizzariaSenaiMVC.Controllers
{
    /// <summary>
    /// Controller responsável pela autenticação do usuário, correspondendo
    /// às telas login.html (formulário de login) e logado.html (área autenticada).
    ///
    /// IMPORTANTE (transparência didática):
    /// O enunciado do trabalho pede um CRUD de Produto com persistência em
    /// banco de dados; ele não exige um sistema de autenticação robusto.
    /// Por isso, este login foi implementado de forma simplificada, apenas
    /// para reaproveitar visualmente as telas login.html/logado.html que
    /// você enviou: ele aceita qualquer e-mail/senha não vazios e guarda o
    /// "usuário logado" na Session. NÃO há verificação contra hash de senha
    /// nem tabela de credenciais no banco. Para um sistema real, seria
    /// necessário usar ASP.NET Core Identity ou validar contra uma tabela
    /// de usuários com senhas criptografadas (hash + salt).
    /// </summary>
    public class ContaController : Controller
    {
        private const string SessionUsuarioKey = "UsuarioLogadoNome";
        private const string SessionEmailKey = "UsuarioLogadoEmail";

        // GET: /Conta/Login
        public IActionResult Login()
        {
            // Se já estiver logado, vai direto para a área logada
            if (HttpContext.Session.GetString(SessionUsuarioKey) != null)
            {
                return RedirectToAction("Index", "Pizza");
            }

            return View(new LoginViewModel());
        }

        // POST: /Conta/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            // Autenticação simplificada (ver observação na documentação da classe).
            // Guarda o e-mail informado na Session, simulando uma sessão autenticada.
            HttpContext.Session.SetString(SessionUsuarioKey, modelo.Email);
            HttpContext.Session.SetString(SessionEmailKey, modelo.Email);

            TempData["MensagemSucesso"] = "Autenticação realizada com sucesso!";
            return RedirectToAction("Index", "Pizza");
        }

        // GET ou POST: /Conta/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
