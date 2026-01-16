using BEXPrueba.Application.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.City
{
    public class CityDTO : BaseDTO
    {
        public string Name { get; set; } = string.Empty;
        public Guid StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
    }
}
