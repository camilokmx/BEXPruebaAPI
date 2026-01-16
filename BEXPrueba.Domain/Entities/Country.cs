using BEXPrueba.Domain.Entities.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BEXPrueba.Domain.Entities
{
    public class Country : BaseEntity
    {
        public string Name { get; private set; }
        public string IsoCode { get; private set; }


        private readonly List<State> _states = new();
        public IReadOnlyCollection<State> States => _states.AsReadOnly();


        private Country() { }

        private Country(string name, string isoCode)
        {
            Name = name;
            IsoCode = isoCode;
        }

        public static Country Create(string name, string isoCode)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del país no puede ser nulo", nameof(name));

            if (string.IsNullOrWhiteSpace(isoCode) || isoCode.Length != 2)
                throw new ArgumentException("El código ISO del país debe tener 2 caracteres", nameof(isoCode));

            return new Country(name.Trim(), isoCode.ToUpper().Trim());
        }

        public void Update(string name, string isoCode)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del país no puede ser nulo", nameof(name));

            if (string.IsNullOrWhiteSpace(isoCode) || isoCode.Length != 2)
                throw new ArgumentException("El código ISO del país debe tener 2 caracteres", nameof(isoCode));

            Name = name.Trim();
            IsoCode = isoCode.ToUpper().Trim();
            UpdatedAt = DateTime.Now;
        }

        public void AddState(State state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));

            _states.Add(state);
        }

    }
}
