using BEXPrueba.Application.DTOs.State;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Services.Contracts
{
    public interface IStateService
    {
        Task<IEnumerable<StateDTO>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<StateDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<StateDTO>> GetByCountryIdAsync(Guid countryId, CancellationToken cancellationToken = default);
        Task<StateDTO> CreateAsync(CreateStateDTO dto, CancellationToken cancellationToken = default);
        Task<StateDTO> UpdateAsync(Guid id, UpdateStateDTO dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
