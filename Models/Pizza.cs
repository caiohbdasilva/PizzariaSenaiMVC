using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PizzariaSenaiMVC.Models
{
    /// <summary>
    /// Entidade de domínio que representa o Produto do sistema: a Pizza.
    /// Esta classe aplica o conceito de Orientação a Objetos para modelar o
    /// produto cadastrado pela pizzaria, contendo no mínimo um atributo de
    /// cada um dos tipos exigidos pelo enunciado do trabalho:
    ///
    ///   - bool   -> Disponivel        (a pizza está disponível para venda?)
    ///   - int    -> TempoPreparoMinutos (tempo de preparo, em minutos)
    ///   - string -> Nome e Descricao  (dados textuais do produto)
    ///
    /// Esta classe é mapeada pelo Entity Framework Core (ver Contexts/PizzariaContext.cs)
    /// para a tabela "pizza" do banco de dados (ver Database/bdpizzaria_sqlserver.sql).
    /// Os atributos [Table] e [Column] abaixo fazem a "tradução" entre os nomes em
    /// PascalCase usados em C# e os nomes em snake_case já existentes no banco.
    /// </summary>
    [Table("pizza")]
    public class Pizza
    {
        /// <summary>
        /// Identificador único do produto (chave primária no banco).
        /// É 0 enquanto o produto ainda não foi salvo no banco; o EF Core
        /// e o SQL Server preenchem este valor automaticamente ao inserir
        /// (coluna IDENTITY).
        /// </summary>
        [Key]
        [Column("id_pizza")]
        public int IdPizza { get; set; }

        /// <summary>
        /// Nome do produto. Atributo do tipo string, de preenchimento obrigatório.
        /// </summary>
        [Required(ErrorMessage = "O nome da pizza é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome da Pizza")]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Descrição/ingredientes do produto. Atributo do tipo string, opcional.
        /// </summary>
        [Display(Name = "Descrição")]
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        [Column("descricao")]
        public string? Descricao { get; set; }

        /// <summary>
        /// Preço de venda do produto.
        /// </summary>
        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, 9999.99, ErrorMessage = "O preço deve ser maior que zero.")]
        [Display(Name = "Preço (R$)")]
        [DataType(DataType.Currency)]
        [Column("preco", TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }

        /// <summary>
        /// Tempo necessário para o preparo da pizza, em minutos.
        /// Atributo do tipo int exigido pelo enunciado.
        /// </summary>
        [Required(ErrorMessage = "O tempo de preparo é obrigatório.")]
        [Range(1, 240, ErrorMessage = "O tempo de preparo deve estar entre 1 e 240 minutos.")]
        [Display(Name = "Tempo de Preparo (min)")]
        [Column("tempo_preparo_minutos")]
        public int TempoPreparoMinutos { get; set; }

        /// <summary>
        /// Indica se o produto está disponível para venda no cardápio.
        /// Atributo do tipo bool exigido pelo enunciado.
        /// </summary>
        [Display(Name = "Disponível no cardápio")]
        [Column("disponivel")]
        public bool Disponivel { get; set; } = true;

        /// <summary>
        /// Propriedade calculada (não persistida) usada apenas na exibição,
        /// convertendo o booleano Disponivel em um texto amigável para a View.
        /// O [NotMapped] avisa o EF Core que esta propriedade NÃO corresponde
        /// a uma coluna do banco; ela só existe em memória, calculada na hora.
        /// </summary>
        [NotMapped]
        public string SituacaoTexto => Disponivel ? "Disponível" : "Indisponível";
    }
}
