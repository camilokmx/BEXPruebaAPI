using BEXPrueba.Application.DTOs.Country;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Services.Contracts
{
    public interface ICountryService
    {
        Task<IEnumerable<CountryDTO>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<CountryDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CountryDTO> CreateAsync(CreateCountryDTO dto, CancellationToken cancellationToken = default);
        Task<CountryDTO> UpdateAsync(Guid id, UpdateCountryDTO dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
