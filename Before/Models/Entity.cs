using System;

namespace Before.Models
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; }
    }
}