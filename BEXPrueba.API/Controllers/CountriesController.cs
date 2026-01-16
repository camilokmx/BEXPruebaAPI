using BEXPrueba.Application.DTOs.Country;
using BEXPrueba.Application.Services.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BEXPrueba.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;
        private readonly ILogger<CountriesController> _logger;

        public CountriesController(ICountryService countryService, ILogger<CountriesController> logger)
        {
            _countryService = countryService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los países
        /// </summary>
        /// <returns>Lista de países</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDTO>>> GetAll(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting all countries");
            var countries = await _countryService.GetAllAsync(cancellationToken);
            return Ok(countries);
        }

        /// <summary>
        /// Obtiene un país por ID
        /// </summary>
        /// <param name="id">ID del país</param>
        /// <returns>País encontrado</returns>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CountryDTO>> GetById(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting country with ID: {CountryId}", id);
            var country = await _countryService.GetByIdAsync(id, cancellationToken);

            if (country == null)
            {
                _logger.LogWarning("Country with ID {CountryId} not found", id);
                return NotFound(new { message = $"Country with ID {id} not found" });
            }

            return Ok(country);
        }

        /// <summary>
        /// Crea un nuevo país
        /// </summary>
        /// <param name="dto">Datos del país a crear</param>
        /// <returns>País creado</returns>
        [HttpPost]
        public async Task<ActionResult<CountryDTO>> Create([FromBody] CreateCountryDTO dto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating new country:  {CountryName}", dto.Name);
            var country = await _countryService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = country.Id }, country);
        }

        /// <summary>
        /// Actualiza un país existente
        /// </summary>
        /// <param name="id">ID del país</param>
        /// <param name="dto">Datos actualizados</param>
        /// <returns>País actualizado</returns>
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CountryDTO>> Update(Guid id, [FromBody] UpdateCountryDTO dto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Updating country with ID: {CountryId}", id);
            var country = await _countryService.UpdateAsync(id, dto, cancellationToken);

            return Ok(country);
        }

        /// <summary>
        /// Elimina un país (soft delete)
        /// </summary>
        /// <param name="id">ID del país</param>
        /// <returns>Sin contenido</returns>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting country with ID: {CountryId}", id);
            await _countryService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
