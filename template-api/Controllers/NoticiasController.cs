using Microsoft.AspNetCore.Mvc;
using TemplateApi.Models;
using TemplateApi.Repositories;

namespace TemplateApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NoticiasController : ControllerBase
{
    private readonly INoticiaRepository _repository;
    private readonly ILogger<NoticiasController> _logger;

    public NoticiasController(INoticiaRepository repository, ILogger<NoticiasController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las noticias
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<Noticia>>> GetAll()
    {
        try
        {
            var noticias = await _repository.GetAllAsync();
            return Ok(noticias);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todas las noticias");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al obtener las noticias");
        }
    }

    /// <summary>
    /// Obtiene una noticia por UniqueId
    /// </summary>
    [HttpGet("{uniqueId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Noticia>> GetByUniqueId(Guid uniqueId)
    {
        try
        {
            var noticia = await _repository.GetByUniqueIdAsync(uniqueId);

            if (noticia == null)
            {
                _logger.LogWarning("Noticia con UniqueId {UniqueId} no encontrada", uniqueId);
                return NotFound($"Noticia con UniqueId {uniqueId} no encontrada");
            }

            return Ok(noticia);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la noticia con UniqueId {UniqueId}", uniqueId);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al obtener la noticia");
        }
    }

    /// <summary>
    /// Crea una nueva noticia
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Noticia>> Create([FromBody] Noticia noticia)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            noticia.UniqueId = Guid.NewGuid();
            noticia.Created = DateTime.Now;

            var noticiaId = await _repository.CreateAsync(noticia);
            noticia.Id = noticiaId;

            _logger.LogInformation("Noticia creada exitosamente con ID {NoticiaId} y UniqueId {UniqueId}",
                noticiaId, noticia.UniqueId);

            return CreatedAtAction(nameof(GetByUniqueId),
                new { uniqueId = noticia.UniqueId }, noticia);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la noticia");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al crear la noticia");
        }
    }

    /// <summary>
    /// Actualiza una noticia existente
    /// </summary>
    [HttpPut("{uniqueId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(Guid uniqueId, [FromBody] Noticia noticia)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (uniqueId != noticia.UniqueId)
            {
                return BadRequest("El UniqueId de la URL no coincide con el UniqueId de la noticia");
            }

            var existingNoticia = await _repository.GetByUniqueIdAsync(uniqueId);
            if (existingNoticia == null)
            {
                _logger.LogWarning("Noticia con UniqueId {UniqueId} no encontrada para actualizar", uniqueId);
                return NotFound($"Noticia con UniqueId {uniqueId} no encontrada");
            }

            noticia.Modified = DateTime.Now;
            var updated = await _repository.UpdateAsync(noticia);

            if (!updated)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error al actualizar la noticia");
            }

            _logger.LogInformation("Noticia con UniqueId {UniqueId} actualizada exitosamente", uniqueId);
            return Ok(noticia);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la noticia con UniqueId {UniqueId}", uniqueId);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al actualizar la noticia");
        }
    }

    /// <summary>
    /// Elimina una noticia
    /// </summary>
    [HttpDelete("{uniqueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(Guid uniqueId)
    {
        try
        {
            var existingNoticia = await _repository.GetByUniqueIdAsync(uniqueId);
            if (existingNoticia == null)
            {
                _logger.LogWarning("Noticia con UniqueId {UniqueId} no encontrada para eliminar", uniqueId);
                return NotFound($"Noticia con UniqueId {uniqueId} no encontrada");
            }

            var deleted = await _repository.DeleteByUniqueIdAsync(uniqueId);

            if (!deleted)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error al eliminar la noticia");
            }

            _logger.LogInformation("Noticia con UniqueId {UniqueId} eliminada exitosamente", uniqueId);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la noticia con UniqueId {UniqueId}", uniqueId);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al eliminar la noticia");
        }
    }
}
