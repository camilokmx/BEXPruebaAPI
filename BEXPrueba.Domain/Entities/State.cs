using BEXPrueba.Domain.Entities.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Domain.Entities
{
    public class State : BaseEntity
    {
        public string Name { get; private set; }
        public Guid CountryId { get; private set; }
        public Country Country { get; private set; } = null!;

        private readonly List<City> _cities = new();
        public IReadOnlyCollection<City> Cities => _cities.AsReadOnly();


        private State() {}

        private State(string name, Guid countryId)
        {
            Name = name;
            CountryId = countryId;
        }

        public static State Create(string name,Guid countryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del no puede ser nulo", nameof(name));

            if (countryId == Guid.Empty)
                throw new ArgumentException("Se necesita un Id de país", nameof(countryId));

            return new State(name.Trim(), countryId);
        }

        public void Update(string name, Guid countryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del no puede ser nulo", nameof(name));

            if (countryId == Guid.Empty)
                throw new ArgumentException("Se necesita un Id de país", nameof(countryId));

            Name = name.Trim();
            CountryId = countryId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddCity(City city)
        {
            if (city == null)
                throw new ArgumentNullException(nameof(city));

            _cities.Add(city);
        }
    }
}
