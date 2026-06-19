using System.ComponentModel.DataAnnotations;

namespace PizzariaSenaiMVC.Models
{
    /// <summary>
    /// Entidade que representa o Cliente da pizzaria, espelhando a tabela
    /// "cliente" definida em Database/bdpizzaria.sql.
    /// Usada nas telas de autenticação (login.html / logado.html).
    /// </summary>
    public class Cliente
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100)]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [StringLength(20)]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
