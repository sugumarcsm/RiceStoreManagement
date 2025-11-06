using System;
using System.ComponentModel.DataAnnotations;

namespace RiceStoreManagement.API.DTOs
{
    /// <summary>
    /// 📦 Immutable Data Transfer Object representing a Product.
    /// 
    /// Acts as a **read/write boundary** between API and domain layers.
    /// - Immutable to ensure thread safety.
    /// - Includes computed read-model properties (e.g., TotalInventoryValue).
    /// - Designed for API stability across versions.
    /// </summary>
    public sealed record ProductDto
    {
        // ------------------------------------------------------------
        // 🔹 Identity
        // ------------------------------------------------------------
        [Required]
        public int Id { get; init; }

        // ------------------------------------------------------------
        // 🔹 Core Information
        // ------------------------------------------------------------
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Product name must be between 3 and 100 characters.")]
        public string Name { get; init; } = string.Empty;

        [Required(ErrorMessage = "Product type is required.")]
        [StringLength(50, ErrorMessage = "Type cannot exceed 50 characters.")]
        public string Type { get; init; } = string.Empty;

        // ------------------------------------------------------------
        // 🔹 Pricing & Stock
        // ------------------------------------------------------------
        [Range(0.01, 1_000_000, ErrorMessage = "Price must be between 0.01 and 1,000,000.")]
        public decimal Price { get; init; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; init; }

        // ------------------------------------------------------------
        // 🔹 Relationships
        // ------------------------------------------------------------
        [Required]
        public int CategoryId { get; init; }

        public string? CategoryName { get; init; }

        /// <summary>
        /// Optional — enables deep object mapping if needed.
        /// </summary>
        public CategoryDto? Category { get; init; }

        // ------------------------------------------------------------
        // 🔹 Audit Metadata (Immutable)
        // ------------------------------------------------------------
        public DateTime CreatedAtUtc { get; init; }
        public DateTime? UpdatedAtUtc { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }

        // ------------------------------------------------------------
        // 🔹 Computed Properties (Read Models)
        // ------------------------------------------------------------
        /// <summary>
        /// Represents the total stock value (for dashboards or reports).
        /// </summary>
        public decimal TotalInventoryValue => Math.Round(Price * Stock, 2);

        /// <summary>
        /// User-friendly stock availability indicator.
        /// </summary>
        public string StockStatus => Stock switch
        {
            <= 0 => "Out of Stock",
            <= 20 => "Low Stock",
            _ => "In Stock"
        };

        // ------------------------------------------------------------
        // 🔹 Utility / Debugging Helpers
        // ------------------------------------------------------------
        public override string ToString()
            => $"{Name} ({Type}) — ₹{Price:N2} | Stock: {Stock} [{StockStatus}]";
    }
}
