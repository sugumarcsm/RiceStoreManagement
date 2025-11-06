using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RiceStoreManagement.API.Models
{
    /// <summary>
    /// The foundation for all entities — handles audit tracking,
    /// soft deletes, and optimistic concurrency.
    /// </summary>
    public abstract class BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }

        // ✅ UTC timestamps for full global consistency
        [Required]
        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

        [Column(TypeName = "timestamp without time zone")]
        public DateTime? UpdatedAtUtc { get; private set; }

        [StringLength(100)]
        public string? CreatedBy { get; private set; }

        [StringLength(100)]
        public string? UpdatedBy { get; private set; }

        public bool IsDeleted { get; private set; }

        [Timestamp]
        public byte[]? RowVersion { get; private set; }

        // 🔹 Factory-style static creator for safer initialization
        public static T Create<T>(string createdBy = "system") where T : BaseEntity, new()
        {
            var entity = new T();
            entity.SetCreated(createdBy);
            return entity;
        }

        // 🔹 Enforces “created once” rule
        public void SetCreated(string createdBy = "system")
        {
            if (CreatedAtUtc != default && CreatedBy != null)
                throw new InvalidOperationException($"{GetType().Name} creation metadata already set.");

            CreatedAtUtc = DateTime.UtcNow;
            CreatedBy = string.IsNullOrWhiteSpace(createdBy) ? "system" : createdBy;
        }

        public void SetUpdated(string updatedBy = "system")
        {
            UpdatedAtUtc = DateTime.UtcNow;
            UpdatedBy = string.IsNullOrWhiteSpace(updatedBy) ? "system" : updatedBy;
        }

        public void MarkAsDeleted(string deletedBy = "system")
        {
            if (!IsDeleted)
            {
                IsDeleted = true;
                SetUpdated(deletedBy);
            }
        }

        public void Restore(string restoredBy = "system")
        {
            if (IsDeleted)
            {
                IsDeleted = false;
                SetUpdated(restoredBy);
            }
        }

        public override string ToString()
        {
            return $"{GetType().Name} [Id={Id}, Created={CreatedAtUtc:u}, Updated={UpdatedAtUtc:u}, Deleted={IsDeleted}]";
        }
    }
}
