using Microsoft.AspNetCore.Mvc;
using TemplateApi.Models;
using TemplateApi.Repositories;
using TemplateApi.Util;

namespace TemplateApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly ICursoRepository _repository;
        private readonly ILogger<CursosController> _logger;

        public CursosController(ICursoRepository repository, ILogger<CursosController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los cursos
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(Response<IEnumerable<Curso>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _repository.GetAll();
                if (!response.success)
                {
                    _logger.LogError("Error al obtener cursos: {Message}", response.message);
                    return StatusCode(500, response);
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los cursos");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<IEnumerable<Curso>> { success = false, message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Obtiene un curso por UniqueId
        /// </summary>
        [HttpGet("{uniqueId:guid}")]
        [ProducesResponseType(typeof(Response<Curso>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUniqueId(Guid uniqueId)
        {
            try
            {
                var response = await _repository.GetByUniqueId(uniqueId);

                if (!response.success || response.data == null)
                {
                    _logger.LogWarning("Curso con UniqueId {UniqueId} no encontrado", uniqueId);
                    return NotFound(new Response<Curso> { success = false, message = $"Curso con UniqueId {uniqueId} no encontrado" });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el curso con UniqueId {UniqueId}", uniqueId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<Curso> { success = false, message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Crea un nuevo curso
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Response<Curso>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] Curso curso)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Response<Curso> { success = false, message = "Datos inválidos", data = curso });
                }

                curso.UniqueId = Guid.NewGuid();
                curso.Created = DateTime.Now;

                var response = await _repository.Create(curso);

                if (!response.success)
                {
                    _logger.LogError("Error al crear curso: {Message}", response.message);
                    return StatusCode(500, response);
                }

                _logger.LogInformation("Curso creado exitosamente con UniqueId {UniqueId}", curso.UniqueId);

                return CreatedAtAction(nameof(GetByUniqueId),
                    new { uniqueId = curso.UniqueId },
                    new Response<Curso> { success = true, data = curso });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el curso");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<Curso> { success = false, message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Actualiza un curso existente
        /// </summary>
        [HttpPut("{uniqueId:guid}")]
        [ProducesResponseType(typeof(Response<Curso>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid uniqueId, [FromBody] Curso curso)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new Response<Curso> { success = false, message = "Datos inválidos" });
                }

                if (uniqueId != curso.UniqueId)
                {
                    return BadRequest(new Response<Curso> { success = false, message = "El UniqueId de la URL no coincide con el UniqueId del curso" });
                }

                var existingResponse = await _repository.GetByUniqueId(uniqueId);
                if (!existingResponse.success || existingResponse.data == null)
                {
                    _logger.LogWarning("Curso con UniqueId {UniqueId} no encontrado para actualizar", uniqueId);
                    return NotFound(new Response<Curso> { success = false, message = $"Curso con UniqueId {uniqueId} no encontrado" });
                }

                curso.Modified = DateTime.Now;
                var response = await _repository.Update(curso);

                if (!response.success)
                {
                    _logger.LogError("Error al actualizar curso: {Message}", response.message);
                    return StatusCode(500, response);
                }

                _logger.LogInformation("Curso con UniqueId {UniqueId} actualizado exitosamente", uniqueId);
                return Ok(new Response<Curso> { success = true, data = curso });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el curso con UniqueId {UniqueId}", uniqueId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<Curso> { success = false, message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Elimina un curso
        /// </summary>
        [HttpDelete("{uniqueId:guid}")]
        [ProducesResponseType(typeof(Response<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(Guid uniqueId)
        {
            try
            {
                var existingResponse = await _repository.GetByUniqueId(uniqueId);
                if (!existingResponse.success || existingResponse.data == null)
                {
                    _logger.LogWarning("Curso con UniqueId {UniqueId} no encontrado para eliminar", uniqueId);
                    return NotFound(new Response<int> { success = false, message = $"Curso con UniqueId {uniqueId} no encontrado" });
                }

                var response = await _repository.DeleteByUniqueId(uniqueId);

                if (!response.success)
                {
                    _logger.LogError("Error al eliminar curso: {Message}", response.message);
                    return StatusCode(500, response);
                }

                _logger.LogInformation("Curso con UniqueId {UniqueId} eliminado exitosamente", uniqueId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el curso con UniqueId {UniqueId}", uniqueId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response<int> { success = false, message = "Error interno del servidor" });
            }
        }
    }
}
