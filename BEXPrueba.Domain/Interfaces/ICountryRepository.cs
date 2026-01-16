using BEXPrueba.Domain.Entities;
using BEXPrueba.Domain.Interfaces.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Domain.Interfaces
{
    public interface ICountryRepository : IRepository<Country>
    {
        Task<Country?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> IsoCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
        Task<Country?> GetWithStatesAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
