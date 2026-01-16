using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, object key)
        : base($"La entidad '{entityName}' con clave '{key}' no fue encontrada")
        {
        }

        public NotFoundException(string message) : base(message)
        {
        }
    }
}
