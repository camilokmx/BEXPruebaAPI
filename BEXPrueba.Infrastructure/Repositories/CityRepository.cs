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
    public class CityRepository : Repository<City>, ICityRepository
    {
        public CityRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<City>> GetByStateIdAsync(Guid stateId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(c => c.StateId == stateId)
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);
        }

        public override async Task<City?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.State)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public override async Task<IEnumerable<City>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.State)
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> NameExistsInStateAsync(string name, Guid stateId, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(s => s.Name.Equals(name) && s.StateId == stateId);

            if (excludeId.HasValue)
                query = query.Where(s => s.Id != excludeId.Value);

            return await query.AnyAsync(cancellationToken);
        }
    }
}
