using BEXPrueba.Domain.Entities;
using BEXPrueba.Domain.Interfaces.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Domain.Interfaces
{
    public interface IStateRepository : IRepository<State>
    {
        Task<IEnumerable<State>> GetByCountryIdAsync(Guid countryId, CancellationToken cancellationToken = default);
        Task<State?> GetWithCitiesAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> NameExistsInCountryAsync(string name, Guid countryId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
