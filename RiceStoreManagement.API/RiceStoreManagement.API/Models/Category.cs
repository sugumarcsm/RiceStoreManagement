using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RiceStoreManagement.API.Models
{
    /// <summary>
    /// Represents a product category in the Rice Store domain.
    /// 
    /// This entity is:
    /// - Domain-driven (contains its own validation rules)
    /// - Immutable by default, mutable only through controlled methods
    /// - Optimized for EF Core & clean separation of concerns
    /// </summary>
    [Table("Categories")]
    [Index(nameof(Name), IsUnique = true)]
    public sealed class Category : BaseEntity
    {
        // ------------------------------------------------------------
        // 🔹 Core Properties
        // ------------------------------------------------------------


        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; private set; } = string.Empty;

        [StringLength(255)]
        public string? Description { get; private set; }

        // ------------------------------------------------------------
        // 🔹 Relationships
        // ------------------------------------------------------------
        public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

        private readonly List<Product> _products = new();

        // ------------------------------------------------------------
        // 🔹 EF Core Constructor (Protected)
        // ------------------------------------------------------------
        private Category() { }

        // ------------------------------------------------------------
        // 🔹 Domain Constructor
        // ------------------------------------------------------------
        public Category(string name, string? description = null, string createdBy = "system")
        {
            SetName(name);
            SetDescription(description);
            SetCreated(createdBy);
        }

        // ------------------------------------------------------------
        // 🔹 Domain Methods (Behavior Encapsulation)
        // ------------------------------------------------------------

        /// <summary>
        /// Updates category name and description with proper validation.
        /// </summary>
        public void UpdateDetails(string name, string? description = null, string updatedBy = "system")
        {
            SetName(name);
            SetDescription(description);
            SetUpdated(updatedBy);
        }

        /// <summary>
        /// Adds a new product to this category (aggregate root behavior).
        /// </summary>
        public void AddProduct(Product product)
        {
            if (product == null)
                throw new DomainValidationException("Product cannot be null.");

            if (product.CategoryId != Id)
                throw new DomainValidationException($"Product {product.Name} does not belong to category '{Name}'.");

            if (_products.Exists(p => p.Id == product.Id))
                throw new DomainValidationException($"Product '{product.Name}' already exists in this category.");

            _products.Add(product);
            SetUpdated("system");
        }

        /// <summary>
        /// Removes a product safely from this category.
        /// </summary>
        public void RemoveProduct(Product product)
        {
            if (product == null)
                throw new DomainValidationException("Product cannot be null.");

            if (!_products.Remove(product))
                throw new DomainValidationException($"Product '{product.Name}' not found in this category.");

            SetUpdated("system");
        }

        // ------------------------------------------------------------
        // 🔹 Validation Logic
        // ------------------------------------------------------------
        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Category name cannot be empty.");

            name = name.Trim();

            if (name.Length < 3 || name.Length > 100)
                throw new DomainValidationException("Category name must be between 3 and 100 characters.");

            Name = name;
        }

        private void SetDescription(string? description)
        {
            if (description != null && description.Length > 255)
                throw new DomainValidationException("Category description cannot exceed 255 characters.");

            Description = description?.Trim();
        }

        // ------------------------------------------------------------
        // 🔹 Utility
        // ------------------------------------------------------------
        public override string ToString() =>
            $"{Name} — {Description ?? "No description"} (Products: {_products.Count})";
    }
}
