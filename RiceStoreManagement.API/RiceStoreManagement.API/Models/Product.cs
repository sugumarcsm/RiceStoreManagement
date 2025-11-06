using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RiceStoreManagement.API.Models
{
    /// <summary>
    /// Represents a product entity in the rice store domain.
    /// Includes rich validation, audit tracking, and domain-level behaviors.
    /// </summary>
    [Table("Products")]
    [Index(nameof(Name))]
    [Index(nameof(CategoryId))]
    public sealed class Product : BaseEntity
    {
        // --------------------------------------------
        // 🔹 Core Fields
        // --------------------------------------------

        [Required, StringLength(100, MinimumLength = 3)]
        public string Name { get; private set; }

        [Required, StringLength(50)]
        public string Type { get; private set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 1_000_000)]
        public decimal Price { get; private set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; private set; }

        [Required, ForeignKey(nameof(Category))]
        public int CategoryId { get; private set; }

        public Category? Category { get; private set; }

        // --------------------------------------------
        // 🔹 EF Core Constructor
        // --------------------------------------------
        private Product() { }

        // --------------------------------------------
        // 🔹 Domain Constructor
        // --------------------------------------------
        private Product(string name, string type, decimal price, int stock, int categoryId, string createdBy)
        {
            SetName(name);
            SetType(type);
            SetPrice(price);
            SetStock(stock);
            SetCategory(categoryId);
            SetCreated(createdBy);
        }

        /// <summary>
        /// Factory-style creation ensuring valid initial state.
        /// </summary>
        public static Product Create(string name, string type, decimal price, int stock, int categoryId, string createdBy = "system")
            => new(name, type, price, stock, categoryId, createdBy);

        // --------------------------------------------
        // 🔹 Domain Behaviors
        // --------------------------------------------

        /// <summary>
        /// Updates core product information with validation and auditing.
        /// </summary>
        public void UpdateDetails(string name, string type, decimal price, int stock, int categoryId, string updatedBy = "system")
        {
            SetName(name);
            SetType(type);
            SetPrice(price);
            SetStock(stock);
            SetCategory(categoryId);
            SetUpdated(updatedBy);
        }

        /// <summary>
        /// Adjusts product price while enforcing domain rules.
        /// </summary>
        public void ChangePrice(decimal newPrice, string updatedBy = "system")
        {
            if (newPrice <= 0)
                throw new DomainValidationException("Price must be greater than zero.");

            if (Math.Abs(Price - newPrice) < 0.01m)
                throw new DomainValidationException("New price must differ from the current price.");

            Price = newPrice;
            SetUpdated(updatedBy);
        }

        /// <summary>
        /// Increases stock quantity.
        /// </summary>
        public void IncreaseStock(int quantity, string updatedBy = "system")
        {
            if (quantity <= 0)
                throw new DomainValidationException("Increase quantity must be greater than zero.");

            Stock += quantity;
            SetUpdated(updatedBy);
        }

        /// <summary>
        /// Reduces stock quantity safely (never below zero).
        /// </summary>
        public void ReduceStock(int quantity, string updatedBy = "system")
        {
            if (quantity <= 0)
                throw new DomainValidationException("Reduce quantity must be greater than zero.");

            if (Stock - quantity < 0)
                throw new DomainValidationException($"Cannot reduce stock below zero. Current: {Stock}, Tried: {quantity}.");

            Stock -= quantity;
            SetUpdated(updatedBy);
        }

        /// <summary>
        /// Changes the category association.
        /// </summary>
        public void SetCategory(int categoryId)
        {
            if (categoryId <= 0)
                throw new DomainValidationException("Invalid category ID.");
            CategoryId = categoryId;
        }

        // --------------------------------------------
        // 🔹 Validation Helpers
        // --------------------------------------------
        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainValidationException("Product name cannot be empty.");

            name = name.Trim();
            if (name.Length < 3 || name.Length > 100)
                throw new DomainValidationException("Product name must be between 3 and 100 characters.");

            Name = name;
        }

        private void SetType(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new DomainValidationException("Product type cannot be empty.");

            type = type.Trim();
            if (type.Length > 50)
                throw new DomainValidationException("Product type cannot exceed 50 characters.");

            Type = type;
        }

        private void SetPrice(decimal price)
        {
            if (price <= 0)
                throw new DomainValidationException("Price must be greater than zero.");
            if (price > 1_000_000)
                throw new DomainValidationException("Price exceeds maximum allowed (1,000,000).");

            Price = price;
        }

        private void SetStock(int stock)
        {
            if (stock < 0)
                throw new DomainValidationException("Stock cannot be negative.");
            Stock = stock;
        }

        // --------------------------------------------
        // 🔹 Computed (Read-only) Properties
        // --------------------------------------------
        [NotMapped]
        public decimal TotalInventoryValue => Math.Round(Price * Stock, 2);

        [NotMapped]
        public string StockStatus => Stock switch
        {
            <= 0 => "Out of Stock",
            <= 20 => "Low Stock",
            _ => "In Stock"
        };

        // --------------------------------------------
        // 🔹 Logging & Debugging
        // --------------------------------------------
        public override string ToString()
            => $"{Name} ({Type}) — ₹{Price:N2} | Stock: {Stock} | Status: {StockStatus}";
    }
}
