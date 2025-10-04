using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CityInfoAPI.Models
{
    public enum AuditAction
    {
        Create,
        Update,
        Delete,
        Login,
        Logout,
        View,
        Export,
        Import,
        Approve,
        Reject,
        Other
    }

    public class AuditLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public AuditAction Action { get; set; }

        [Required]
        [StringLength(100)]
        public string EntityName { get; set; } = string.Empty;

        public int? EntityId { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string UserId { get; set; } = string.Empty;

        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [StringLength(45)]
        public string IpAddress { get; set; } = string.Empty;

        [StringLength(500)]
        public string UserAgent { get; set; } = string.Empty;

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string Module { get; set; } = string.Empty;

        [StringLength(100)]
        public string Controller { get; set; } = string.Empty;

        [StringLength(100)]
        public string ActionMethod { get; set; } = string.Empty;

        public bool IsSuccess { get; set; } = true;

        public string? ErrorMessage { get; set; }
    }
}