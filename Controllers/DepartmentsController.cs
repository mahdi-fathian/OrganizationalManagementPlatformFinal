using CityInfoAPI.Data;
using CityInfoAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CityInfoAPI.Controllers
{
    [ApiController]
    [Route("api/departments")]
    [Authorize]
    public class DepartmentsController : ControllerBase
    {
        private readonly CityInfoContext _context;

        public DepartmentsController(CityInfoContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all departments with pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var query = _context.Departments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d => d.Name.Contains(search) || d.Description.Contains(search));
            }

            var totalCount = await query.CountAsync();
            var departments = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Manager = d.Manager,
                    Phone = d.Phone,
                    Email = d.Email,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget,
                    IsActive = d.IsActive,
                    CreatedAt = d.CreatedAt,
                    ModifiedAt = d.ModifiedAt,
                    ParentDepartmentId = d.ParentDepartmentId,
                    ParentDepartmentName = d.ParentDepartment != null ? d.ParentDepartment.Name : null
                })
                .ToListAsync();

            return Ok(new { departments, totalCount, page, pageSize });
        }

        /// <summary>
        /// Get department by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.ParentDepartment)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            return Ok(new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                Manager = department.Manager,
                Phone = department.Phone,
                Email = department.Email,
                EmployeeCount = department.EmployeeCount,
                Budget = department.Budget,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                ModifiedAt = department.ModifiedAt,
                ParentDepartmentId = department.ParentDepartmentId,
                ParentDepartmentName = department.ParentDepartment != null ? department.ParentDepartment.Name : null
            });
        }

        /// <summary>
        /// Create a new department
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment([FromBody] DepartmentCreateDto departmentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var department = new Department
            {
                Name = departmentDto.Name,
                Description = departmentDto.Description,
                Manager = departmentDto.Manager,
                Phone = departmentDto.Phone,
                Email = departmentDto.Email,
                EmployeeCount = departmentDto.EmployeeCount,
                Budget = departmentDto.Budget,
                ParentDepartmentId = departmentDto.ParentDepartmentId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                Manager = department.Manager,
                Phone = department.Phone,
                Email = department.Email,
                EmployeeCount = department.EmployeeCount,
                Budget = department.Budget,
                IsActive = department.IsActive,
                CreatedAt = department.CreatedAt,
                ModifiedAt = department.ModifiedAt,
                ParentDepartmentId = department.ParentDepartmentId
            });
        }

        /// <summary>
        /// Update department
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentUpdateDto departmentDto)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            // Update fields if provided
            if (departmentDto.Name != null) department.Name = departmentDto.Name;
            if (departmentDto.Description != null) department.Description = departmentDto.Description;
            if (departmentDto.Manager != null) department.Manager = departmentDto.Manager;
            if (departmentDto.Phone != null) department.Phone = departmentDto.Phone;
            if (departmentDto.Email != null) department.Email = departmentDto.Email;
            if (departmentDto.EmployeeCount.HasValue) department.EmployeeCount = departmentDto.EmployeeCount.Value;
            if (departmentDto.Budget.HasValue) department.Budget = departmentDto.Budget.Value;
            if (departmentDto.ParentDepartmentId.HasValue) department.ParentDepartmentId = departmentDto.ParentDepartmentId.Value;
            if (departmentDto.IsActive.HasValue) department.IsActive = departmentDto.IsActive.Value;

            department.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Delete department
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Get department hierarchy
        /// </summary>
        [HttpGet("hierarchy")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartmentHierarchy()
        {
            var departments = await _context.Departments
                .Include(d => d.ParentDepartment)
                .Where(d => d.IsActive)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Manager = d.Manager,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget,
                    ParentDepartmentId = d.ParentDepartmentId,
                    ParentDepartmentName = d.ParentDepartment != null ? d.ParentDepartment.Name : null
                })
                .ToListAsync();

            return Ok(departments);
        }

        /// <summary>
        /// Get sub-departments
        /// </summary>
        [HttpGet("{id}/sub-departments")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetSubDepartments(int id)
        {
            var subDepartments = await _context.Departments
                .Where(d => d.ParentDepartmentId == id && d.IsActive)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Manager = d.Manager,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget
                })
                .ToListAsync();

            return Ok(subDepartments);
        }

        /// <summary>
        /// Get department employees
        /// </summary>
        [HttpGet("{id}/employees")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetDepartmentEmployees(int id)
        {
            var employees = await _context.Employees
                .Where(e => e.DepartmentId == id && e.IsActive)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Position = e.Position,
                    EmployeeCode = e.EmployeeCode,
                    EmploymentType = e.EmploymentType.ToString(),
                    Salary = e.Salary,
                    HireDate = e.HireDate
                })
                .ToListAsync();

            return Ok(employees);
        }

        /// <summary>
        /// Get department projects
        /// </summary>
        [HttpGet("{id}/projects")]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetDepartmentProjects(int id)
        {
            var projects = await _context.Projects
                .Where(p => p.DepartmentId == id && p.IsActive)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Status = p.Status.ToString(),
                    Priority = p.Priority.ToString(),
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Budget = p.Budget,
                    Progress = p.Progress
                })
                .ToListAsync();

            return Ok(projects);
        }

        /// <summary>
        /// Get department statistics
        /// </summary>
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<object>> GetDepartmentStatistics()
        {
            var totalDepartments = await _context.Departments.CountAsync(d => d.IsActive);
            var totalEmployees = await _context.Employees.CountAsync(e => e.IsActive);
            var totalBudget = await _context.Departments.SumAsync(d => d.Budget);

            var departmentStats = await _context.Departments
                .Where(d => d.IsActive)
                .Select(d => new
                {
                    DepartmentName = d.Name,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget,
                    ProjectCount = d.Projects.Count(p => p.IsActive)
                })
                .ToListAsync();

            return Ok(new
            {
                TotalDepartments = totalDepartments,
                TotalEmployees = totalEmployees,
                TotalBudget = totalBudget,
                DepartmentBreakdown = departmentStats
            });
        }

        /// <summary>
        /// Search departments
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> SearchDepartments([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query is required.");
            }

            var departments = await _context.Departments
                .Where(d => d.Name.Contains(query) || d.Description.Contains(query))
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Manager = d.Manager,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget
                })
                .ToListAsync();

            return Ok(departments);
        }

        /// <summary>
        /// Get top departments by budget
        /// </summary>
        [HttpGet("top-by-budget")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetTopDepartmentsByBudget([FromQuery] int count = 10)
        {
            var departments = await _context.Departments
                .Where(d => d.IsActive)
                .OrderByDescending(d => d.Budget)
                .Take(count)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Manager = d.Manager,
                    Budget = d.Budget,
                    EmployeeCount = d.EmployeeCount
                })
                .ToListAsync();

            return Ok(departments);
        }

        /// <summary>
        /// Get departments with high employee count
        /// </summary>
        [HttpGet("high-employee-count")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartmentsWithHighEmployeeCount([FromQuery] int threshold = 50)
        {
            var departments = await _context.Departments
                .Where(d => d.EmployeeCount >= threshold && d.IsActive)
                .OrderByDescending(d => d.EmployeeCount)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Manager = d.Manager,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget
                })
                .ToListAsync();

            return Ok(departments);
        }

        /// <summary>
        /// Bulk update department budgets
        /// </summary>
        [HttpPut("bulk-budget-update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BulkUpdateBudgets([FromBody] BulkBudgetUpdateDto dto)
        {
            var departments = await _context.Departments
                .Where(d => dto.DepartmentIds.Contains(d.Id))
                .ToListAsync();

            foreach (var department in departments)
            {
                department.Budget = dto.NewBudget;
                department.ModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Updated budgets for {departments.Count} departments" });
        }

        /// <summary>
        /// Get department performance report
        /// </summary>
        [HttpGet("{id}/performance-report")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<object>> GetDepartmentPerformanceReport(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .Include(d => d.Projects)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            var report = new
            {
                DepartmentName = department.Name,
                TotalEmployees = department.Employees.Count(e => e.IsActive),
                TotalProjects = department.Projects.Count(p => p.IsActive),
                CompletedProjects = department.Projects.Count(p => p.Status == ProjectStatus.Completed),
                InProgressProjects = department.Projects.Count(p => p.Status == ProjectStatus.InProgress),
                TotalBudget = department.Budget,
                AverageProjectProgress = department.Projects.Any() ?
                    department.Projects.Where(p => p.IsActive).Average(p => p.Progress) : 0
            };

            return Ok(report);
        }

        /// <summary>
        /// Export departments data
        /// </summary>
        [HttpGet("export")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ExportDepartments([FromQuery] string format = "json")
        {
            var departments = await _context.Departments
                .Where(d => d.IsActive)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Manager = d.Manager,
                    Phone = d.Phone,
                    Email = d.Email,
                    EmployeeCount = d.EmployeeCount,
                    Budget = d.Budget,
                    ParentDepartmentName = d.ParentDepartment != null ? d.ParentDepartment.Name : null
                })
                .ToListAsync();

            if (format.ToLower() == "csv")
            {
                return Ok(departments);
            }

            return Ok(departments);
        }
    }

    // DTOs
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
        public decimal Budget { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ParentDepartmentId { get; set; }
        public string? ParentDepartmentName { get; set; }
    }

    public class DepartmentCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
        public decimal Budget { get; set; }
        public int? ParentDepartmentId { get; set; }
    }

    public class DepartmentUpdateDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Manager { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int? EmployeeCount { get; set; }
        public decimal? Budget { get; set; }
        public int? ParentDepartmentId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class BulkBudgetUpdateDto
    {
        public List<int> DepartmentIds { get; set; } = new List<int>();
        public decimal NewBudget { get; set; }
    }

    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
    }

    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Budget { get; set; }
        public int Progress { get; set; }
    }
}