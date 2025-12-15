using System;

namespace After.Models
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; }
    }
}