using CityInfoAPI.Data;
using CityInfoAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CityInfoAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly CityInfoContext _context;

        public ProductsController(CityInfoContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all products with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? category = null,
            [FromQuery] string? brand = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            var query = _context.Products.Include(p => p.Company).AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(p => p.Brand == brand);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            var totalCount = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Description = p.Description,
                    Price = p.Price,
                    Cost = p.Cost,
                    StockQuantity = p.StockQuantity,
                    MinStockLevel = p.MinStockLevel,
                    MaxStockLevel = p.MaxStockLevel,
                    Category = p.Category,
                    Brand = p.Brand,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    ModifiedAt = p.ModifiedAt,
                    CompanyId = p.CompanyId,
                    CompanyName = p.Company.Name
                })
                .ToListAsync();

            return Ok(new { products, totalCount, page, pageSize });
        }

        /// <summary>
        /// Get product by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Company)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            return Ok(new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,
                Cost = product.Cost,
                StockQuantity = product.StockQuantity,
                MinStockLevel = product.MinStockLevel,
                MaxStockLevel = product.MaxStockLevel,
                Category = product.Category,
                Brand = product.Brand,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                ModifiedAt = product.ModifiedAt,
                CompanyId = product.CompanyId,
                CompanyName = product.Company.Name
            });
        }

        /// <summary>
        /// Create a new product
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] ProductCreateDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = new Product
            {
                Name = productDto.Name,
                SKU = productDto.SKU,
                Description = productDto.Description,
                Price = productDto.Price,
                Cost = productDto.Cost,
                StockQuantity = productDto.StockQuantity,
                MinStockLevel = productDto.MinStockLevel,
                MaxStockLevel = productDto.MaxStockLevel,
                Category = productDto.Category,
                Brand = productDto.Brand,
                CompanyId = productDto.CompanyId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,
                Cost = product.Cost,
                StockQuantity = product.StockQuantity,
                MinStockLevel = product.MinStockLevel,
                MaxStockLevel = product.MaxStockLevel,
                Category = product.Category,
                Brand = product.Brand,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                ModifiedAt = product.ModifiedAt,
                CompanyId = product.CompanyId
            });
        }

        /// <summary>
        /// Update product
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductUpdateDto productDto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            // Update fields if provided
            if (productDto.Name != null) product.Name = productDto.Name;
            if (productDto.SKU != null) product.SKU = productDto.SKU;
            if (productDto.Description != null) product.Description = productDto.Description;
            if (productDto.Price.HasValue) product.Price = productDto.Price.Value;
            if (productDto.Cost.HasValue) product.Cost = productDto.Cost.Value;
            if (productDto.StockQuantity.HasValue) product.StockQuantity = productDto.StockQuantity.Value;
            if (productDto.MinStockLevel.HasValue) product.MinStockLevel = productDto.MinStockLevel.Value;
            if (productDto.MaxStockLevel.HasValue) product.MaxStockLevel = productDto.MaxStockLevel.Value;
            if (productDto.Category != null) product.Category = productDto.Category;
            if (productDto.Brand != null) product.Brand = productDto.Brand;
            if (productDto.CompanyId.HasValue) product.CompanyId = productDto.CompanyId.Value;
            if (productDto.IsActive.HasValue) product.IsActive = productDto.IsActive.Value;

            product.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Delete product
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Get products by category
        /// </summary>
        [HttpGet("by-category/{category}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByCategory(string category)
        {
            var products = await _context.Products
                .Include(p => p.Company)
                .Where(p => p.Category == category && p.IsActive)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Price = p.Price,
                    Category = p.Category,
                    Brand = p.Brand,
                    StockQuantity = p.StockQuantity,
                    CompanyName = p.Company.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        /// <summary>
        /// Get products by company
        /// </summary>
        [HttpGet("by-company/{companyId}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByCompany(int companyId)
        {
            var products = await _context.Products
                .Include(p => p.Company)
                .Where(p => p.CompanyId == companyId && p.IsActive)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Price = p.Price,
                    Category = p.Category,
                    Brand = p.Brand,
                    StockQuantity = p.StockQuantity,
                    CompanyName = p.Company.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        /// <summary>
        /// Search products
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> SearchProducts([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search query is required.");
            }

            var products = await _context.Products
                .Include(p => p.Company)
                .Where(p => p.Name.Contains(query) ||
                           p.Description.Contains(query) ||
                           p.Category.Contains(query) ||
                           p.Brand.Contains(query))
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Price = p.Price,
                    Category = p.Category,
                    Brand = p.Brand,
                    CompanyName = p.Company.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        /// <summary>
        /// Get low stock products
        /// </summary>
        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetLowStockProducts()
        {
            var products = await _context.Products
                .Include(p => p.Company)
                .Where(p => p.StockQuantity <= p.MinStockLevel && p.IsActive)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    StockQuantity = p.StockQuantity,
                    MinStockLevel = p.MinStockLevel,
                    Category = p.Category,
                    CompanyName = p.Company.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        /// <summary>
        /// Update stock quantity
        /// </summary>
        [HttpPatch("{id}/stock")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] StockUpdateDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            product.StockQuantity = dto.Quantity;
            product.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Stock updated successfully" });
        }

        /// <summary>
        /// Get product statistics
        /// </summary>
        [HttpGet("statistics")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<object>> GetProductStatistics()
        {
            var stats = await _context.Products
                .Where(p => p.IsActive)
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price),
                    TotalValue = g.Sum(p => p.Price * p.StockQuantity)
                })
                .ToListAsync();

            var totalProducts = await _context.Products.CountAsync(p => p.IsActive);
            var totalValue = await _context.Products.SumAsync(p => p.Price * p.StockQuantity);
            var lowStockCount = await _context.Products.CountAsync(p => p.StockQuantity <= p.MinStockLevel && p.IsActive);

            return Ok(new
            {
                TotalProducts = totalProducts,
                TotalValue = totalValue,
                LowStockCount = lowStockCount,
                CategoryBreakdown = stats
            });
        }

        /// <summary>
        /// Bulk update product prices
        /// </summary>
        [HttpPut("bulk-price-update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BulkUpdatePrices([FromBody] BulkPriceUpdateDto dto)
        {
            var products = await _context.Products
                .Where(p => dto.ProductIds.Contains(p.Id))
                .ToListAsync();

            foreach (var product in products)
            {
                product.Price = dto.NewPrice;
                product.ModifiedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Updated prices for {products.Count} products" });
        }

        /// <summary>
        /// Get top selling products (placeholder - would need order data)
        /// </summary>
        [HttpGet("top-selling")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetTopSellingProducts([FromQuery] int count = 10)
        {
            // This is a placeholder - in a real scenario, you'd join with order data
            var products = await _context.Products
                .Include(p => p.Company)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Price) // Placeholder ordering
                .Take(count)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    Price = p.Price,
                    Category = p.Category,
                    Brand = p.Brand,
                    CompanyName = p.Company.Name
                })
                .ToListAsync();

            return Ok(products);
        }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
    }

    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public int CompanyId { get; set; }
    }

    public class ProductUpdateDto
    {
        public string? Name { get; set; }
        public string? SKU { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public decimal? Cost { get; set; }
        public int? StockQuantity { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public string? Category { get; set; }
        public string? Brand { get; set; }
        public int? CompanyId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class StockUpdateDto
    {
        public int Quantity { get; set; }
    }

    public class BulkPriceUpdateDto
    {
        public List<int> ProductIds { get; set; } = new List<int>();
        public decimal NewPrice { get; set; }
    }
}