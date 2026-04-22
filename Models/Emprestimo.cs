using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Models;

/// <summary>
/// Representa o registro de um empréstimo de livro na biblioteca.
/// </summary>
public class Emprestimo
{
    /// <summary>
    /// Identificador único do empréstimo.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// ID do livro que está sendo emprestado.
    /// </summary>
    /// <example>10</example>
    [Required]
    public int LivroId { get; set; }

    /// <summary>
    /// Nome do usuário que pegou o livro.
    /// </summary>
    /// <example>João Silva</example>
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(200)]
    public string NomeUsuario { get; set; } = string.Empty;

    /// <summary>
    /// Data em que o empréstimo foi realizado.
    /// </summary>
    public DateTime DataEmprestimo { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data limite para a devolução do livro (Padrão: 14 dias após o empréstimo).
    /// </summary>
    public DateTime DataDevolucaoPrevista { get; set; } = DateTime.UtcNow.AddDays(14);

    /// <summary>
    /// Data em que o livro foi efetivamente entregue. Nulo se ainda estiver com o usuário.
    /// </summary>
    public DateTime? DataDevolucaoEfetiva { get; set; }

    /// <summary>
    /// Situação atual do empréstimo (0 = Ativo, 1 = Devolvido, 2 = Atrasado).
    /// </summary>
    public StatusEmprestimo Status { get; set; } = StatusEmprestimo.Ativo;
}

/// <summary>
/// Estados possíveis de um empréstimo.
/// </summary>
public enum StatusEmprestimo
{
    /// <summary> Empréstimo em andamento dentro do prazo. </summary>
    Ativo,
    /// <summary> Livro já retornado à biblioteca. </summary>
    Devolvido,
    /// <summary> Prazo de devolução expirado. </summary>
    Atrasado
}