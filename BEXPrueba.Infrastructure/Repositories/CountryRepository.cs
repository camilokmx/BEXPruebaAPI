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
    public class CountryRepository : Repository<Country>, ICountryRepository
    {
        public CountryRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Country?> GetByCodeAsync(string isoCode, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.IsoCode == isoCode.ToUpper(), cancellationToken);
        }

        public async Task<bool> IsoCodeExistsAsync(string isoCode, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(c => c.IsoCode == isoCode.ToUpper());

            if (excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<Country?> GetWithStatesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.States)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public override async Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.OrderBy(c => c.Name).ToListAsync(cancellationToken);
        }

       
    }
}
