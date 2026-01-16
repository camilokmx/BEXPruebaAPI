using BEXPrueba.Application.DTOs.State;
using BEXPrueba.Application.Services.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BEXPrueba.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class StatesController : ControllerBase
    {
        private readonly IStateService _stateService;
        private readonly ILogger<StatesController> _logger;

        public StatesController(IStateService stateService, ILogger<StatesController> logger)
        {
            _stateService = stateService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los estados
        /// </summary>
        /// <returns>Lista de estados</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StateDTO>>> GetAll(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting all states");
            var states = await _stateService.GetAllAsync(cancellationToken);
            return Ok(states);
        }

        /// <summary>
        /// Obtiene un estado por ID
        /// </summary>
        /// <param name="id">ID del estado</param>
        /// <returns>Estado encontrado</returns>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<StateDTO>> GetById(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting state with ID: {StateId}", id);
            var state = await _stateService.GetByIdAsync(id, cancellationToken);

            if (state == null)
            {
                _logger.LogWarning("State with ID {StateId} not found", id);
                return NotFound(new { message = $"State with ID {id} not found" });
            }

            return Ok(state);
        }

        /// <summary>
        /// Obtiene estados por ID de país
        /// </summary>
        /// <param name="countryId">ID del país</param>
        /// <returns>Lista de estados del país</returns>
        [HttpGet("by-country/{countryId:guid}")]
        public async Task<ActionResult<IEnumerable<StateDTO>>> GetByCountryId(Guid countryId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting states for country ID: {CountryId}", countryId);
            var states = await _stateService.GetByCountryIdAsync(countryId, cancellationToken);
            return Ok(states);
        }

        /// <summary>
        /// Crea un nuevo estado
        /// </summary>
        /// <param name="dto">Datos del estado a crear</param>
        /// <returns>Estado creado</returns>
        [HttpPost]
        public async Task<ActionResult<StateDTO>> Create([FromBody] CreateStateDTO dto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating new state: {StateName}", dto.Name);
            var state = await _stateService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = state.Id }, state);
        }

        /// <summary>
        /// Actualiza un estado existente
        /// </summary>
        /// <param name="id">ID del estado</param>
        /// <param name="dto">Datos actualizados</param>
        /// <returns>Estado actualizado</returns>
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<StateDTO>> Update(Guid id, [FromBody] UpdateStateDTO dto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Updating state with ID: {StateId}", id);
            var state = await _stateService.UpdateAsync(id, dto, cancellationToken);

            return Ok(state);
        }

        /// <summary>
        /// Elimina un estado (soft delete)
        /// </summary>
        /// <param name="id">ID del estado</param>
        /// <returns>Sin contenido</returns>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting state with ID: {StateId}", id);
            await _stateService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
