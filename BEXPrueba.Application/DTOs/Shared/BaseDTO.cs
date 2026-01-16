using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.DTOs.Shared
{
    public abstract class BaseDTO
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
