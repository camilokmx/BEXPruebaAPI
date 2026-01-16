using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Domain.Entities.Shared
{
    public abstract class BaseEntity
    {
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        protected BaseEntity() { 
        
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            IsActive = true;
        }

    }
}
