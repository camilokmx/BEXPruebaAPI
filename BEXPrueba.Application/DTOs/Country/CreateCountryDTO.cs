using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.Country
{
    public class CreateCountryDTO
    {
        public string Name { get; set; } = string.Empty;
        public string IsoCode { get; set; } = string.Empty;
    }
}
