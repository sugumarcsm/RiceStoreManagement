using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RiceStoreManagement.API.DTOs
{
    /// <summary>
    /// Represents a read-only snapshot of a product category.
    /// Acts as the boundary contract between API and domain models.
    /// Immutable, safe for serialization, and easy to consume in UI layers.
    /// </summary>
    public sealed class CategoryDto
    {
        // ------------------------------------------------------------
        // 🔹 Identity
        // ------------------------------------------------------------
        [Required]
        public int Id { get; init; }

        // ------------------------------------------------------------
        // 🔹 Core Info
        // ------------------------------------------------------------
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Category name must be between 3 and 100 characters.")]
        public string Name { get; init; } = string.Empty;

        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string? Description { get; init; }

        // ------------------------------------------------------------
        // 🔹 Relationships
        // ------------------------------------------------------------
        /// <summary>
        /// Optional list of products belonging to this category.
        /// Exposed only when explicitly expanded (avoid circular refs).
        /// </summary>
        public IReadOnlyList<ProductDto>? Products { get; init; }

        // ------------------------------------------------------------
        // 🔹 Audit Info
        // ------------------------------------------------------------
        public DateTime CreatedAtUtc { get; init; }
        public DateTime? UpdatedAtUtc { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }

        // ------------------------------------------------------------
        // 🔹 Computed / Read Models
        // ------------------------------------------------------------
        /// <summary>
        /// Returns the total number of products in this category.
        /// </summary>
        public int ProductCount => Products?.Count ?? 0;

        /// <summary>
        /// Returns a user-friendly summary.
        /// </summary>
        public string Summary =>
            $"{Name} — {ProductCount} product{(ProductCount == 1 ? "" : "s")}";

        // ------------------------------------------------------------
        // 🔹 Utility Overrides
        // ------------------------------------------------------------
        public override string ToString() =>
            $"{Name} ({ProductCount} items)";
    }
}
