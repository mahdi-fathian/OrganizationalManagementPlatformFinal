using CityInfoAPI.Data;
using CityInfoAPI.Models;
using CityInfoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CityInfoAPI.Controllers
{
    [ApiController]
    [Route("api/companies")]
    [Authorize]
    public class CompaniesController : ControllerBase
    {
        private readonly CityInfoContext _context;

        public CompaniesController(CityInfoContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all companies with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? industry = null,
            [FromQuery] string? city = null)
        {
            var query = _context.Companies.AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search) || c.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(industry))
            {
                query = query.Where(c => c.Industry == industry);
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                query = query.Where(c => c.City == city);
            }

            var totalCount = await query.CountAsync();
            var companies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    RegistrationNumber = c.RegistrationNumber,
                    Address = c.Address,
                    City = c.City,
                    PostalCode = c.PostalCode,
                    Phone = c.Phone,
                    Email = c.Email,
                    Website = c.Website,
                    Description = c.Description,
                    EmployeeCount = c.EmployeeCount,
                    FoundedDate = c.FoundedDate,
                    AnnualRevenue = c.AnnualRevenue,
                    Industry = c.Industry,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    ModifiedAt = c.ModifiedAt
                })
                .ToListAsync();

            return Ok(new { companies, totalCount, page, pageSize });
        }

        /// <summary>
        /// Get company by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyDto>> GetCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound($"Company with ID {id} not found.");
            }

            return Ok(new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                RegistrationNumber = company.RegistrationNumber,
                Address = company.Address,
                City = company.City,
                PostalCode = company.PostalCode,
                Phone = company.Phone,
                Email = company.Email,
                Website = company.Website,
                Description = company.Description,
                EmployeeCount = company.EmployeeCount,
                FoundedDate = company.FoundedDate,
                AnnualRevenue = company.AnnualRevenue,
                Industry = company.Industry,
                IsActive = company.IsActive,
                CreatedAt = company.CreatedAt,
                ModifiedAt = company.ModifiedAt
            });
        }

        /// <summary>
        /// Create a new company
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<CompanyDto>> CreateCompany([FromBody] CompanyCreateDto companyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var company = new Company
            {
                Name = companyDto.Name,
                RegistrationNumber = companyDto.RegistrationNumber,
                Address = companyDto.Address,
                City = companyDto.City,
                PostalCode = companyDto.PostalCode,
                Phone = companyDto.Phone,
                Email = companyDto.Email,
                Website = companyDto.Website,
                Description = companyDto.Description,
                EmployeeCount = companyDto.EmployeeCount,
                FoundedDate = companyDto.FoundedDate,
                AnnualRevenue = companyDto.AnnualRevenue,
                Industry = companyDto.Industry,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCompany), new { id = company.Id }, new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                RegistrationNumber = company.RegistrationNumber,
                Address = company.Address,
                City = company.City,
                PostalCode = company.PostalCode,
                Phone = company.Phone,
                Email = company.Email,
                Website = company.Website,
                Description = company.Description,
                EmployeeCount = company.EmployeeCount,
                FoundedDate = company.FoundedDate,
                AnnualRevenue = company.AnnualRevenue,
                Industry = company.Industry,
                IsActive = company.IsActive,
                CreatedAt = company.CreatedAt,
                ModifiedAt = company.ModifiedAt
            });
        }

        /// <summary>
        /// Update company
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] CompanyUpdateDto companyDto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound($"Company with ID {id} not found.");
            }

            // Update fields if provided
            if (companyDto.Name != null) company.Name = companyDto.Name;
            if (companyDto.Address != null) company.Address = companyDto.Address;
            if (companyDto.City != null) company.City = companyDto.City;
            if (companyDto.PostalCode != null) company.PostalCode = companyDto.PostalCode;
            if (companyDto.Phone != null) company.Phone = companyDto.Phone;
            if (companyDto.Email != null) company.Email = companyDto.Email;
            if (companyDto.Website != null) company.Website = companyDto.Website;
            if (companyDto.Description != null) company.Description = companyDto.Description;
            if (companyDto.EmployeeCount.HasValue) company.EmployeeCount = companyDto.EmployeeCount.Value;
            if (companyDto.AnnualRevenue.HasValue) company.AnnualRevenue = companyDto.AnnualRevenue.Value;
            if (companyDto.Industry != null) company.Industry = companyDto.Industry;
            if (companyDto.IsActive.HasValue) company.IsActive = companyDto.IsActive.Value;

            company.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Delete company
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound($"Company with ID {id} not found.");
            }

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Get companies by industry
        /// </summary>
        [HttpGet("by-industry/{industry}")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompaniesByIndustry(string industry)
        {
            var companies = await _context.Companies
                .Where(c => c.Industry == industry && c.IsActive)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    City = c.City,
                    Industry = c.Industry,
                    EmployeeCount = c.EmployeeCount,
                    AnnualRevenue = c.AnnualRevenue
                })
                .ToListAsync();

            return Ok(companies);
        }

        /// <summary>
        /// Get companies by city
        /// </summary>
        [HttpGet("by-city/{city}")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompaniesByCity(string city)
        {
            var companies = await _context.Companies
                .Where(c => c.City == city && c.IsActive)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    City = c.City,
                    Industry = c.Industry,
                    EmployeeCount = c.EmployeeCount,
                    AnnualRevenue = c.AnnualRevenue
                })
                .ToListAsync();

            return Ok(companies);
        }

        /// <summary>
        /// Get company statistics
        /// </summary>
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<object>> GetCompanyStatistics()
        {
            var stats = await _context.Companies
                .Where(c => c.IsActive)
                .GroupBy(c => c.Industry)
                .Select(g => new
                {
                    Industry = g.Key,
                    Count = g.Count(),
                    TotalEmployees = g.Sum(c => c.EmployeeCount),
                    AverageRevenue = g.Average(c => c.AnnualRevenue)
                })
                .ToListAsync();

            var totalCompanies = await _context.Companies.CountAsync(c => c.IsActive);
            var totalEmployees = await _context.Companies.SumAsync(c => c.EmployeeCount);
            var totalRevenue = await _context.Companies.SumAsync(c => c.AnnualRevenue);

            return Ok(new
            {
                TotalCompanies = totalCompanies,
                TotalEmployees = totalEmployees,
                TotalRevenue = totalRevenue,
                IndustryBreakdown = stats
            });
        }

        /// <summary>
        /// Search companies
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> SearchCompanies([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query is required.");
            }

            var companies = await _context.Companies
                .Where(c => c.Name.Contains(query) ||
                           c.Description.Contains(query) ||
                           c.Industry.Contains(query))
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    City = c.City,
                    Industry = c.Industry,
                    Description = c.Description
                })
                .ToListAsync();

            return Ok(companies);
        }

        /// <summary>
        /// Get top companies by revenue
        /// </summary>
        [HttpGet("top-by-revenue")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetTopCompaniesByRevenue([FromQuery] int count = 10)
        {
            var companies = await _context.Companies
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.AnnualRevenue)
                .Take(count)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    AnnualRevenue = c.AnnualRevenue,
                    Industry = c.Industry,
                    EmployeeCount = c.EmployeeCount
                })
                .ToListAsync();

            return Ok(companies);
        }

        /// <summary>
        /// Get companies founded after specific year
        /// </summary>
        [HttpGet("founded-after/{year}")]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompaniesFoundedAfter(int year)
        {
            var companies = await _context.Companies
                .Where(c => c.FoundedDate.Year >= year && c.IsActive)
                .OrderBy(c => c.FoundedDate)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    FoundedDate = c.FoundedDate,
                    Industry = c.Industry
                })
                .ToListAsync();

            return Ok(companies);
        }

        /// <summary>
        /// Bulk update company status
        /// </summary>
        [HttpPut("bulk-status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkStatusUpdateDto dto)
        {
            var companies = await _context.Companies
                .Where(c => dto.CompanyIds.Contains(c.Id))
                .ToListAsync();

            foreach (var company in companies)
            {
                company.IsActive = dto.IsActive;
                company.ModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Updated {companies.Count} companies" });
        }

        /// <summary>
        /// Export companies data
        /// </summary>
        [HttpGet("export")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ExportCompanies([FromQuery] string format = "json")
        {
            var companies = await _context.Companies
                .Where(c => c.IsActive)
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    RegistrationNumber = c.RegistrationNumber,
                    Address = c.Address,
                    City = c.City,
                    Phone = c.Phone,
                    Email = c.Email,
                    Industry = c.Industry,
                    EmployeeCount = c.EmployeeCount,
                    AnnualRevenue = c.AnnualRevenue,
                    FoundedDate = c.FoundedDate
                })
                .ToListAsync();

            if (format.ToLower() == "csv")
            {
                // Return CSV format
                return Ok(companies);
            }

            return Ok(companies);
        }
    }

    public class BulkStatusUpdateDto
    {
        public List<int> CompanyIds { get; set; } = new List<int>();
        public bool IsActive { get; set; }
    }
}