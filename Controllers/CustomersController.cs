using CityInfoAPI.Data;
using CityInfoAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CityInfoAPI.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly CityInfoContext _context;

        public CustomersController(CityInfoContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all customers with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? city = null,
            [FromQuery] string? customerType = null)
        {
            var query = _context.Customers.AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.FirstName.Contains(search) ||
                                       c.LastName.Contains(search) ||
                                       c.Email.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                query = query.Where(c => c.City == city);
            }

            if (!string.IsNullOrWhiteSpace(customerType))
            {
                query = query.Where(c => c.CustomerType == customerType);
            }

            var totalCount = await query.CountAsync();
            var customers = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    Address = c.Address,
                    City = c.City,
                    PostalCode = c.PostalCode,
                    Country = c.Country,
                    DateOfBirth = c.DateOfBirth,
                    CustomerType = c.CustomerType,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    ModifiedAt = c.ModifiedAt,
                    TotalOrdersAmount = c.TotalOrdersAmount,
                    TotalOrdersCount = c.TotalOrdersCount
                })
                .ToListAsync();

            return Ok(new { customers, totalCount, page, pageSize });
        }

        /// <summary>
        /// Get customer by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }

            return Ok(new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                City = customer.City,
                PostalCode = customer.PostalCode,
                Country = customer.Country,
                DateOfBirth = customer.DateOfBirth,
                CustomerType = customer.CustomerType,
                IsActive = customer.IsActive,
                CreatedAt = customer.CreatedAt,
                ModifiedAt = customer.ModifiedAt,
                TotalOrdersAmount = customer.TotalOrdersAmount,
                TotalOrdersCount = customer.TotalOrdersCount
            });
        }

        /// <summary>
        /// Create a new customer
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<ActionResult<CustomerDto>> CreateCustomer([FromBody] CustomerCreateDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = new Customer
            {
                FirstName = customerDto.FirstName,
                LastName = customerDto.LastName,
                Email = customerDto.Email,
                Phone = customerDto.Phone,
                Address = customerDto.Address,
                City = customerDto.City,
                PostalCode = customerDto.PostalCode,
                Country = customerDto.Country,
                DateOfBirth = customerDto.DateOfBirth,
                CustomerType = customerDto.CustomerType,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                TotalOrdersAmount = 0,
                TotalOrdersCount = 0
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                City = customer.City,
                PostalCode = customer.PostalCode,
                Country = customer.Country,
                DateOfBirth = customer.DateOfBirth,
                CustomerType = customer.CustomerType,
                IsActive = customer.IsActive,
                CreatedAt = customer.CreatedAt,
                ModifiedAt = customer.ModifiedAt,
                TotalOrdersAmount = customer.TotalOrdersAmount,
                TotalOrdersCount = customer.TotalOrdersCount
            });
        }

        /// <summary>
        /// Update customer
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerUpdateDto customerDto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }

            // Update fields if provided
            if (customerDto.FirstName != null) customer.FirstName = customerDto.FirstName;
            if (customerDto.LastName != null) customer.LastName = customerDto.LastName;
            if (customerDto.Email != null) customer.Email = customerDto.Email;
            if (customerDto.Phone != null) customer.Phone = customerDto.Phone;
            if (customerDto.Address != null) customer.Address = customerDto.Address;
            if (customerDto.City != null) customer.City = customerDto.City;
            if (customerDto.PostalCode != null) customer.PostalCode = customerDto.PostalCode;
            if (customerDto.Country != null) customer.Country = customerDto.Country;
            if (customerDto.DateOfBirth.HasValue) customer.DateOfBirth = customerDto.DateOfBirth.Value;
            if (customerDto.CustomerType != null) customer.CustomerType = customerDto.CustomerType;
            if (customerDto.IsActive.HasValue) customer.IsActive = customerDto.IsActive.Value;

            customer.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Delete customer
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found.");
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Get customers by city
        /// </summary>
        [HttpGet("by-city/{city}")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomersByCity(string city)
        {
            var customers = await _context.Customers
                .Where(c => c.City == city && c.IsActive)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    City = c.City,
                    CustomerType = c.CustomerType,
                    TotalOrdersAmount = c.TotalOrdersAmount
                })
                .ToListAsync();

            return Ok(customers);
        }

        /// <summary>
        /// Get customers by type
        /// </summary>
        [HttpGet("by-type/{type}")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomersByType(string type)
        {
            var customers = await _context.Customers
                .Where(c => c.CustomerType == type && c.IsActive)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    City = c.City,
                    CustomerType = c.CustomerType,
                    TotalOrdersAmount = c.TotalOrdersAmount
                })
                .ToListAsync();

            return Ok(customers);
        }

        /// <summary>
        /// Search customers
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> SearchCustomers([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query is required.");
            }

            var customers = await _context.Customers
                .Where(c => c.FirstName.Contains(query) ||
                           c.LastName.Contains(query) ||
                           c.Email.Contains(query) ||
                           c.Phone.Contains(query))
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    City = c.City,
                    CustomerType = c.CustomerType
                })
                .ToListAsync();

            return Ok(customers);
        }

        /// <summary>
        /// Get top customers by order amount
        /// </summary>
        [HttpGet("top-by-orders")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetTopCustomersByOrders([FromQuery] int count = 10)
        {
            var customers = await _context.Customers
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.TotalOrdersAmount)
                .Take(count)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    TotalOrdersAmount = c.TotalOrdersAmount,
                    TotalOrdersCount = c.TotalOrdersCount
                })
                .ToListAsync();

            return Ok(customers);
        }

        /// <summary>
        /// Get customer statistics
        /// </summary>
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<object>> GetCustomerStatistics()
        {
            var stats = await _context.Customers
                .Where(c => c.IsActive)
                .GroupBy(c => c.CustomerType)
                .Select(g => new
                {
                    CustomerType = g.Key,
                    Count = g.Count(),
                    TotalOrdersAmount = g.Sum(c => c.TotalOrdersAmount),
                    AverageOrdersAmount = g.Average(c => c.TotalOrdersAmount)
                })
                .ToListAsync();

            var totalCustomers = await _context.Customers.CountAsync(c => c.IsActive);
            var totalOrdersAmount = await _context.Customers.SumAsync(c => c.TotalOrdersAmount);
            var averageOrderValue = totalCustomers > 0 ? totalOrdersAmount / totalCustomers : 0;

            return Ok(new
            {
                TotalCustomers = totalCustomers,
                TotalOrdersAmount = totalOrdersAmount,
                AverageOrderValue = averageOrderValue,
                TypeBreakdown = stats
            });
        }

        /// <summary>
        /// Get customers with recent activity
        /// </summary>
        [HttpGet("recent-activity")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomersWithRecentActivity([FromQuery] int days = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);

            var customers = await _context.Customers
                .Where(c => c.IsActive && c.ModifiedAt >= cutoffDate)
                .OrderByDescending(c => c.ModifiedAt)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    ModifiedAt = c.ModifiedAt,
                    TotalOrdersAmount = c.TotalOrdersAmount
                })
                .ToListAsync();

            return Ok(customers);
        }

        /// <summary>
        /// Bulk update customer status
        /// </summary>
        [HttpPut("bulk-status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] CustomerBulkStatusDto dto)
        {
            var customers = await _context.Customers
                .Where(c => dto.CustomerIds.Contains(c.Id))
                .ToListAsync();

            foreach (var customer in customers)
            {
                customer.IsActive = dto.IsActive;
                customer.ModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Updated {customers.Count} customers" });
        }

        /// <summary>
        /// Get customer order history
        /// </summary>
        [HttpGet("{id}/orders")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetCustomerOrderHistory(int id)
        {
            var orders = await _context.Orders
                .Include(o => o.Company)
                .Where(o => o.CustomerId == id)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    OrderDate = o.OrderDate,
                    Status = o.Status.ToString(),
                    TotalAmount = o.TotalAmount,
                    CompanyName = o.Company.Name
                })
                .ToListAsync();

            return Ok(orders);
        }

        /// <summary>
        /// Export customers data
        /// </summary>
        [HttpGet("export")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ExportCustomers([FromQuery] string format = "json")
        {
            var customers = await _context.Customers
                .Where(c => c.IsActive)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    Address = c.Address,
                    City = c.City,
                    Country = c.Country,
                    CustomerType = c.CustomerType,
                    TotalOrdersAmount = c.TotalOrdersAmount,
                    TotalOrdersCount = c.TotalOrdersCount
                })
                .ToListAsync();

            if (format.ToLower() == "csv")
            {
                return Ok(customers);
            }

            return Ok(customers);
        }
    }

    // DTOs
    public class CustomerDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string CustomerType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public decimal TotalOrdersAmount { get; set; }
        public int TotalOrdersCount { get; set; }
    }

    public class CustomerCreateDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string CustomerType { get; set; } = string.Empty;
    }

    public class CustomerUpdateDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? CustomerType { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CustomerBulkStatusDto
    {
        public List<int> CustomerIds { get; set; } = new List<int>();
        public bool IsActive { get; set; }
    }
}