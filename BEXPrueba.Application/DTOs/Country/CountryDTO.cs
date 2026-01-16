using BEXPrueba.Application.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.Country
{
    public class CountryDTO : BaseDTO
    {
        public string Name { get; set; } = string.Empty;
        public string IsoCode { get; set; } = string.Empty;
    }
}
