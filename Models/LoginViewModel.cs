using System.ComponentModel.DataAnnotations;

namespace PizzariaSenaiMVC.Models
{
    /// <summary>
    /// ViewModel utilizado exclusivamente pela tela de Login (login.html).
    /// Não é persistido no banco; serve apenas para transportar os dados
    /// do formulário entre a View e o ContaController.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "E-mail Corporativo")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe sua senha.")]
        [DataType(DataType.Password)]
        [Display(Name = "Chave de Segurança")]
        public string Senha { get; set; } = string.Empty;
    }
}
