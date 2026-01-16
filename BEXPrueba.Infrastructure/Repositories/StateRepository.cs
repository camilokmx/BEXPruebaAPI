using BEXPrueba.Domain.Entities;
using BEXPrueba.Domain.Interfaces;
using BEXPrueba.Infrastructure.Data;
using BEXPrueba.Infrastructure.Repositories.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Infrastructure.Repositories
{
    public class StateRepository : Repository<State> , IStateRepository
    {
        public StateRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<State>> GetByCountryIdAsync(Guid countryId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(s => s.CountryId == countryId)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<State?> GetWithCitiesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(s => s.Cities)
                .Include(s => s.Country)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<bool> NameExistsInCountryAsync(string name, Guid countryId, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(s => s.Name.Equals(name) && s.CountryId == countryId);

            if (excludeId.HasValue)
                query = query.Where(s => s.Id != excludeId.Value);

            return await query.AnyAsync(cancellationToken);
        }

        public override async Task<State?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(s => s.Country)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public override async Task<IEnumerable<State>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(s => s.Country)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }
    }
}
