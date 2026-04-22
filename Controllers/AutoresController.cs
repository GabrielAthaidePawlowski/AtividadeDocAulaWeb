using BibliotecaApi.Data;
using BibliotecaApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Autores")]
public class AutoresController : ControllerBase
{
    private readonly BibliotecaRepository _repo;

    public AutoresController(BibliotecaRepository repo) => _repo = repo;

    /// <summary>
    /// Recupera a lista completa de autores cadastrados.
    /// </summary>
    /// <returns>Uma coleção de autores.</returns>
    /// <response code="200">Retorna a lista de autores com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Autor>), StatusCodes.Status200OK)]
    public IActionResult ObterTodos()
    {
        return Ok(_repo.ObterAutores());
    }

    /// <summary>
    /// Busca um autor pelo seu identificador exclusivo.
    /// </summary>
    /// <param name="id">O ID numérico do autor.</param>
    /// <response code="200">Retorna o autor encontrado.</response>
    /// <response code="404">Caso o autor com o ID informado não exista.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Autor), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ObterPorId(int id)
    {
        var autor = _repo.ObterAutorPorId(id);
        if (autor == null)
            return NotFound(new { mensagem = $"Autor com ID {id} não encontrado." });
        return Ok(autor);
    }

    /// <summary>
    /// Realiza o cadastro de um novo autor no sistema.
    /// </summary>
    /// <param name="autor">Objeto contendo os dados do autor (Nome, País, etc).</param>
    /// <response code="201">Autor criado com sucesso.</response>
    /// <response code="400">Dados enviados são inválidos.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Autor), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Criar([FromBody] Autor autor)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = _repo.CriarAutor(autor);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    /// <summary>
    /// Atualiza as informações de um autor existente.
    /// </summary>
    /// <param name="id">ID do autor a ser atualizado.</param>
    /// <param name="autor">Novos dados do autor.</param>
    /// <response code="204">Atualização realizada com sucesso.</response>
    /// <response code="404">Autor não encontrado para atualização.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Atualizar(int id, [FromBody] Autor autor)
    {
        if (!_repo.AtualizarAutor(id, autor))
            return NotFound(new { mensagem = $"Autor com ID {id} não encontrado." });
        return NoContent();
    }

    /// <summary>
    /// Exclui permanentemente um autor do cadastro.
    /// </summary>
    /// <param name="id">ID do autor a ser removido.</param>
    /// <response code="204">Autor removido com sucesso.</response>
    /// <response code="404">Autor não encontrado para exclusão.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Remover(int id)
    {
        if (!_repo.RemoverAutor(id))
            return NotFound(new { mensagem = $"Autor com ID {id} não encontrado." });
        return NoContent();
    }
}