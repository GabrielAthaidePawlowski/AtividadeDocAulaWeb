namespace BibliotecaApi.Models;

/// <summary>
/// Estrutura padrão para retorno de listas com paginação.
/// </summary>
/// <typeparam name="T">O tipo do objeto que está sendo listado (ex: Livro, Autor).</typeparam>
public class RespostaPaginada<T>
{
    /// <summary>
    /// Lista contendo os registros da página atual.
    /// </summary>
    public List<T> Itens { get; set; } = new();

    /// <summary>
    /// Número da página que foi solicitada.
    /// </summary>
    /// <example>1</example>
    public int Pagina { get; set; }

    /// <summary>
    /// Quantidade de itens retornados nesta página.
    /// </summary>
    /// <example>10</example>
    public int TamanhoPagina { get; set; }

    /// <summary>
    /// Quantidade total de registros existentes no banco de dados.
    /// </summary>
    /// <example>150</example>
    public int TotalItens { get; set; }

    /// <summary>
    /// Quantidade total de páginas disponíveis com base no tamanho da página.
    /// </summary>
    /// <example>15</example>
    public int TotalPaginas => (int)Math.Ceiling((double)TotalItens / TamanhoPagina);
}
