using BEXPrueba.Application.DTOs.City;
using BEXPrueba.Application.Services.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BEXPrueba.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;
        private readonly ILogger<CitiesController> _logger;

        public CitiesController(ICityService cityService, ILogger<CitiesController> logger)
        {
            _cityService = cityService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las ciudades
        /// </summary>
        /// <returns>Lista de ciudades</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityDTO>>> GetAll(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting all cities");
            var cities = await _cityService.GetAllAsync(cancellationToken);
            return Ok(cities);
        }

        /// <summary>
        /// Obtiene una ciudad por ID
        /// </summary>
        /// <param name="id">ID de la ciudad</param>
        /// <returns>Ciudad encontrada</returns>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CityDTO>> GetById(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting city with ID: {CityId}", id);
            var city = await _cityService.GetByIdAsync(id, cancellationToken);

            if (city == null)
            {
                _logger.LogWarning("City with ID {CityId} not found", id);
                return NotFound(new { message = $"City with ID {id} not found" });
            }

            return Ok(city);
        }

        /// <summary>
        /// Obtiene ciudades por ID de estado
        /// </summary>
        /// <param name="stateId">ID del estado</param>
        /// <returns>Lista de ciudades del estado</returns>
        [HttpGet("by-state/{stateId:guid}")]
        public async Task<ActionResult<IEnumerable<CityDTO>>> GetByStateId(Guid stateId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting cities for state ID: {StateId}", stateId);
            var cities = await _cityService.GetByStateIdAsync(stateId, cancellationToken);
            return Ok(cities);
        }

        /// <summary>
        /// Crea una nueva ciudad
        /// </summary>
        /// <param name="dto">Datos de la ciudad a crear</param>
        /// <returns>Ciudad creada</returns>
        [HttpPost]
        public async Task<ActionResult<CityDTO>> Create([FromBody] CreateCityDTO dto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating new city: {CityName}", dto.Name);
            var city = await _cityService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = city.Id }, city);
        }

        /// <summary>
        /// Actualiza una ciudad existente
        /// </summary>
        /// <param name="id">ID de la ciudad</param>
        /// <param name="dto">Datos actualizados</param>
        /// <returns>Ciudad actualizada</returns>
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CityDTO>> Update(Guid id, [FromBody] UpdateCityDTO dto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Updating city with ID: {CityId}", id);
            var city = await _cityService.UpdateAsync(id, dto, cancellationToken);

            return Ok(city);
        }

        /// <summary>
        /// Elimina una ciudad (soft delete)
        /// </summary>
        /// <param name="id">ID de la ciudad</param>
        /// <returns>Sin contenido</returns>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting city with ID: {CityId}", id);
            await _cityService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
