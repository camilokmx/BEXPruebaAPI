using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.City
{
    public class CreateCityDTO
    {
        public string Name { get; set; } = string.Empty;
        public Guid StateId { get; set; }
    }
}
