using BEXPrueba.Application.DTOs.City;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Services.Contracts
{
    public interface ICityService
    {
        Task<IEnumerable<CityDTO>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<CityDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<CityDTO>> GetByStateIdAsync(Guid stateId, CancellationToken cancellationToken = default);
        Task<CityDTO> CreateAsync(CreateCityDTO dto, CancellationToken cancellationToken = default);
        Task<CityDTO> UpdateAsync(Guid id, UpdateCityDTO dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
