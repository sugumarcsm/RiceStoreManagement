//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace RiceStoreManagement.API.Models
//{
//    /// <summary>
//    /// Represents a customer entity with full auditing, validation, and lifecycle support.
//    /// </summary>
//    [Table("Customers")]
//    public class Customer : BaseEntity
//    {
//        [Required, MaxLength(100)]
//        public string Name { get; private set; }

//        [Required, MaxLength(100)]
//        [EmailAddress]
//        public string Email { get; private set; }

//        [MaxLength(15)]
//        [Phone]
//        public string? PhoneNumber { get; private set; }

//        [MaxLength(200)]
//        public string? Address { get; private set; }

//        // Navigation property — one customer can have multiple orders or purchases later
//        public virtual ICollection<Order> Orders { get; private set; } = new HashSet<Order>();

//        private Customer() { } // EF Core constructor

//        private Customer(string name, string email, string? phone, string? address, string createdBy)
//        {
//            SetCreated(createdBy);
//            SetDetails(name, email, phone, address);
//        }

//        /// <summary>
//        /// Factory method to safely create a new customer instance.
//        /// </summary>
//        public static Customer Create(string name, string email, string? phone = null, string? address = null, string createdBy = "system")
//        {
//            return new Customer(name, email, phone, address, createdBy);
//        }

//        /// <summary>
//        /// Updates customer details with automatic timestamp tracking.
//        /// </summary>
//        public void UpdateDetails(string name, string email, string? phone = null, string? address = null, string updatedBy = "system")
//        {
//            SetDetails(name, email, phone, address);
//            SetUpdated(updatedBy);
//        }

//        private void SetDetails(string name, string email, string? phone, string? address)
//        {
//            if (string.IsNullOrWhiteSpace(name))
//                throw new ArgumentException("Customer name cannot be empty.");

//            if (string.IsNullOrWhiteSpace(email))
//                throw new ArgumentException("Customer email cannot be empty.");

//            Name = name.Trim();
//            Email = email.Trim().ToLowerInvariant();
//            PhoneNumber = phone?.Trim();
//            Address = address?.Trim();
//        }

//        public override string ToString()
//        {
//            return $"{Name} ({Email}) - Created {CreatedAtUtc:u}";
//        }
//    }
//}
