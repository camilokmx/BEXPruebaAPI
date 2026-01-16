using BEXPrueba.Domain.Entities.Shared;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace BEXPrueba.Domain.Entities
{
    public class City : BaseEntity
    {
        public string Name { get; private set; }
        public Guid StateId { get; private set; }
        public State State { get; private set; }

        private City(string name, Guid stateId)
        {
            Name = name;
            StateId = stateId;
        }

        public static City Create(string name, Guid stateId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre de la ciudad no puede ser nulo", nameof(name));

            if (stateId == Guid.Empty)
                throw new ArgumentException("Se necesita un Id de departamento", nameof(stateId));

            return new City(name.Trim(), stateId);
        }

        public void Update(string name, Guid stateId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre de la ciudad no puede ser nulo", nameof(name));

            if (stateId == Guid.Empty)
                throw new ArgumentException("Se necesita un Id de departamento", nameof(stateId));

            Name = name.Trim();
            StateId = stateId;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}

