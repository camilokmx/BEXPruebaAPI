using BEXPrueba.Domain.Entities;
using BEXPrueba.Domain.Interfaces.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Domain.Interfaces
{
    public interface ICityRepository : IRepository<City>
    {
        Task<IEnumerable<City>> GetByStateIdAsync(Guid stateId, CancellationToken cancellationToken = default);
        Task<bool> NameExistsInStateAsync(string name, Guid stateId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
