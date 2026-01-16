using BEXPrueba.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace BEXPrueba.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Country> Countries => Set<Country>();
        public DbSet<State> States => Set<State>();
        public DbSet<City> Cities => Set<City>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            //Utilizo IsActive para filtrar los registros no "Eliminados"
            modelBuilder.Entity<Country>().HasQueryFilter(c => c.IsActive);
            modelBuilder.Entity<State>().HasQueryFilter(s => s.IsActive);
            modelBuilder.Entity<City>().HasQueryFilter(c => c.IsActive);
        }
    }
}
