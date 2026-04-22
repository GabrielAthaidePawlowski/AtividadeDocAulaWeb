using BibliotecaApi.Data;
using BibliotecaApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Empréstimos")]
public class EmprestimosController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public EmprestimosController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Lista todos os empréstimos realizados.
    /// </summary>
    /// <returns>Uma lista de todos os registros de empréstimo.</returns>
    /// <response code="200">Retorna a lista de empréstimos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Emprestimo>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos()
    {
        return Ok(_repo.ObterEmprestimos());
    }

    /// <summary>
    /// Obtém os detalhes de um empréstimo específico por ID.
    /// </summary>
    /// <param name="id">ID numérico do empréstimo.</param>
    /// <response code="200">Empréstimo encontrado com sucesso.</response>
    /// <response code="404">ID do empréstimo não existe no sistema.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var emprestimo = _repo.ObterEmprestimoPorId(id);
        if (emprestimo == null)
            return NotFound(new { mensagem = $"Empréstimo com ID {id} não encontrado." });
        return Ok(emprestimo);
    }

    /// <summary>
    /// Registra um novo empréstimo de livro.
    /// </summary>
    /// <remarks>
    /// O livro precisa estar disponível e cadastrado para que o empréstimo seja concluído.
    /// </remarks>
    /// <param name="emprestimo">Dados do novo empréstimo.</param>
    /// <response code="201">Empréstimo criado com sucesso.</response>
    /// <response code="400">Dados da requisição inválidos.</response>
    /// <response code="409">Livro não encontrado ou já está emprestado.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Emprestimo), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Criar([FromBody] Emprestimo emprestimo)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = _repo.CriarEmprestimo(emprestimo);
        if (criado == null)
            return Conflict(new { mensagem = "Livro não encontrado ou não está disponível para empréstimo." });

        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>
    /// Realiza a devolução de um livro emprestado.
    /// </summary>
    /// <param name="id">ID do empréstimo a ser finalizado.</param>
    /// <response code="200">Livro devolvido e registro atualizado.</response>
    /// <response code="404">Empréstimo não encontrado ou o livro já foi devolvido anteriormente.</response>
    [HttpPatch("{id:int}/devolver")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Devolver(int id)
    {
        if (!_repo.DevolverLivro(id))
            return NotFound(new { mensagem = "Empréstimo não encontrado ou já devolvido." });

        var emprestimo = _repo.ObterEmprestimoPorId(id);
        return Ok(new { mensagem = "Livro devolvido com sucesso.", emprestimo });
    }
}