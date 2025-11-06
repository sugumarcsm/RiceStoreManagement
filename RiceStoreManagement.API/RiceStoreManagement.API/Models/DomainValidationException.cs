using System;

namespace RiceStoreManagement.API.Models
{
    /// <summary>
    /// Custom exception for business rule or domain validation failures.
    /// Prevents invalid entity states.
    /// </summary>
    public sealed class DomainValidationException : Exception
    {
        public DomainValidationException(string message) : base(message) { }
    }
}
