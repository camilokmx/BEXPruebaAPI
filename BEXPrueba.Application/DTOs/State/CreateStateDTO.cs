using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.State
{
    public class CreateStateDTO
    {
        public string Name { get; set; } = string.Empty;
        public Guid CountryId { get; set; }
    }
}
