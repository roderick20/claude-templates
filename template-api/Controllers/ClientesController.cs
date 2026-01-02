using Microsoft.AspNetCore.Mvc;
using TemplateApi.Models;
using TemplateApi.Repositories;

namespace TemplateApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _repository;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(IClienteRepository repository, ILogger<ClientesController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los clientes
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetAll()
    {
        try
        {
            var clientes = await _repository.GetAllAsync();
            return Ok(clientes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todos los clientes");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al obtener los clientes");
        }
    }

    /// <summary>
    /// Obtiene un cliente por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Cliente>> GetById(int id)
    {
        try
        {
            var cliente = await _repository.GetByIdAsync(id);

            if (cliente == null)
            {
                _logger.LogWarning("Cliente con ID {ClienteId} no encontrado", id);
                return NotFound($"Cliente con ID {id} no encontrado");
            }

            return Ok(cliente);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el cliente con ID {ClienteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al obtener el cliente");
        }
    }

    /// <summary>
    /// Crea un nuevo cliente
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Cliente>> Create([FromBody] Cliente cliente)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            cliente.FechaRegistro = DateTime.Now;
            var clienteId = await _repository.CreateAsync(cliente);
            cliente.ClienteId = clienteId;

            _logger.LogInformation("Cliente creado exitosamente con ID {ClienteId}", clienteId);
            return CreatedAtAction(nameof(GetById), new { id = clienteId }, cliente);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear el cliente");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al crear el cliente");
        }
    }

    /// <summary>
    /// Actualiza un cliente existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] Cliente cliente)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != cliente.ClienteId)
            {
                return BadRequest("El ID de la URL no coincide con el ID del cliente");
            }

            var existingCliente = await _repository.GetByIdAsync(id);
            if (existingCliente == null)
            {
                _logger.LogWarning("Cliente con ID {ClienteId} no encontrado para actualizar", id);
                return NotFound($"Cliente con ID {id} no encontrado");
            }

            var updated = await _repository.UpdateAsync(cliente);

            if (!updated)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error al actualizar el cliente");
            }

            _logger.LogInformation("Cliente con ID {ClienteId} actualizado exitosamente", id);
            return Ok(cliente);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el cliente con ID {ClienteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al actualizar el cliente");
        }
    }

    /// <summary>
    /// Elimina un cliente
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var existingCliente = await _repository.GetByIdAsync(id);
            if (existingCliente == null)
            {
                _logger.LogWarning("Cliente con ID {ClienteId} no encontrado para eliminar", id);
                return NotFound($"Cliente con ID {id} no encontrado");
            }

            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error al eliminar el cliente");
            }

            _logger.LogInformation("Cliente con ID {ClienteId} eliminado exitosamente", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el cliente con ID {ClienteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Error al eliminar el cliente");
        }
    }
}
