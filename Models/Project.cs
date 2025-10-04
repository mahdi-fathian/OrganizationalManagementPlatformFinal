using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CityInfoAPI.Models
{
    public enum ProjectStatus
    {
        Planning,
        InProgress,
        OnHold,
        Completed,
        Cancelled
    }

    public enum ProjectPriority
    {
        Low,
        Medium,
        High,
        Critical
    }

    public class Project
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? ActualEndDate { get; set; }

        [Required]
        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

        [Required]
        public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;

        public decimal Budget { get; set; }

        public decimal ActualCost { get; set; }

        public int Progress { get; set; } // Percentage 0-100

        [StringLength(100)]
        public string ProjectManager { get; set; } = string.Empty;

        [StringLength(100)]
        public string Client { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedAt { get; set; }

        public int DepartmentId { get; set; }

        // Navigation properties
        public Department Department { get; set; } = null!;
        public ICollection<Employee> TeamMembers { get; set; } = new List<Employee>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}