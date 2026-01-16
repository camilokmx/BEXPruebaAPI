using BEXPrueba.Application.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.State
{
    public class StateDTO : BaseDTO
    {
        public string Name { get; set; } = string.Empty;
        public Guid CountryId { get; set; }
        public string CountryName { get; set; } = string.Empty;
    }
}
