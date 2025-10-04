using CityInfoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CityInfoAPI.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new CityInfoContext(
                serviceProvider.GetRequiredService<DbContextOptions<CityInfoContext>>());

            // Check if data already exists
            if (context.Roles.Any() || context.Users.Any())
            {
                return; // Data already seeded
            }

            // Seed roles
            var roles = new[]
            {
                new Role { Name = "Admin", Description = "System Administrator", IsActive = true },
                new Role { Name = "Manager", Description = "Department Manager", IsActive = true },
                new Role { Name = "Employee", Description = "Company Employee", IsActive = true },
                new Role { Name = "Client", Description = "External Client", IsActive = true }
            };

            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();

            // Seed admin user
            var adminRole = await context.Roles.FirstAsync(r => r.Name == "Admin");
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@cityinfo.com",
                PasswordHash = HashPassword("Admin@123"),
                FirstName = "System",
                LastName = "Administrator",
                PhoneNumber = "+1234567890",
                IsActive = true,
                IsEmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            adminUser.UserRoles.Add(new UserRole { RoleId = adminRole.Id });
            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();

            // Seed sample cities - commented out since Cities DbSet is not available in context
            // Cities seeding is skipped as the table already exists in the database
            /*
            var cities = new[]
            {
                new CityDto
                {
                    Name = "Tehran",
                    Description = "The capital and largest city of Iran",
                    Population = 9000000,
                    Country = "Iran",
                    Region = "Tehran Province",
                    Latitude = 35.6892,
                    Longitude = 51.3890,
                    EstablishedDate = new DateTime(1796, 1, 1),
                    IsCapital = true,
                    TimeZone = "Asia/Tehran",
                    OfficialLanguage = "Persian",
                    Currency = "Iranian Rial",
                    AreaKm2 = 730.0,
                    Mayor = "Alireza Zakani",
                    Website = "tehran.ir",
                    TouristRating = 8
                },
                new CityDto
                {
                    Name = "Isfahan",
                    Description = "Historical city known for its Persian architecture",
                    Population = 2200000,
                    Country = "Iran",
                    Region = "Isfahan Province",
                    Latitude = 32.6546,
                    Longitude = 51.6680,
                    EstablishedDate = new DateTime(1050, 1, 1),
                    IsCapital = false,
                    TimeZone = "Asia/Tehran",
                    OfficialLanguage = "Persian",
                    Currency = "Iranian Rial",
                    AreaKm2 = 551.0,
                    TouristRating = 9
                },
                new CityDto
                {
                    Name = "Shiraz",
                    Description = "City of poets, wine, and flowers",
                    Population = 1900000,
                    Country = "Iran",
                    Region = "Fars Province",
                    Latitude = 29.5918,
                    Longitude = 52.5837,
                    EstablishedDate = new DateTime(1760, 1, 1),
                    IsCapital = false,
                    TimeZone = "Asia/Tehran",
                    OfficialLanguage = "Persian",
                    Currency = "Iranian Rial",
                    AreaKm2 = 340.0,
                    TouristRating = 9
                }
            };

            await context.Cities.AddRangeAsync(cities);
            await context.SaveChangesAsync();
            */

            // Seed sample companies
            var companies = new[]
            {
                new Company
                {
                    Name = "Tech Solutions Ltd",
                    RegistrationNumber = "TS123456",
                    Address = "123 Tech Street",
                    City = "Tehran",
                    PostalCode = "12345",
                    Phone = "+98211234567",
                    Email = "info@techsolutions.com",
                    Website = "www.techsolutions.com",
                    Description = "Leading technology solutions provider",
                    EmployeeCount = 150,
                    FoundedDate = new DateTime(2010, 1, 1),
                    AnnualRevenue = 5000000,
                    Industry = "Technology",
                    IsActive = true
                },
                new Company
                {
                    Name = "Global Trading Co",
                    RegistrationNumber = "GT789012",
                    Address = "456 Commerce Ave",
                    City = "Isfahan",
                    PostalCode = "67890",
                    Phone = "+98311234567",
                    Email = "contact@globaltrading.com",
                    Website = "www.globaltrading.com",
                    Description = "International trading and commerce",
                    EmployeeCount = 75,
                    FoundedDate = new DateTime(2005, 6, 15),
                    AnnualRevenue = 2500000,
                    Industry = "Trading",
                    IsActive = true
                }
            };

            await context.Companies.AddRangeAsync(companies);
            await context.SaveChangesAsync();

            // Seed sample customers
            var customers = new[]
            {
                new Customer
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@email.com",
                    Phone = "+1234567890",
                    Address = "123 Main Street",
                    City = "Tehran",
                    PostalCode = "12345",
                    Country = "Iran",
                    DateOfBirth = new DateTime(1985, 5, 15),
                    CustomerType = "Individual",
                    IsActive = true,
                    TotalOrdersAmount = 1500.00m,
                    TotalOrdersCount = 3
                },
                new Customer
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@email.com",
                    Phone = "+1234567891",
                    Address = "456 Oak Avenue",
                    City = "Isfahan",
                    PostalCode = "67890",
                    Country = "Iran",
                    DateOfBirth = new DateTime(1990, 8, 22),
                    CustomerType = "Individual",
                    IsActive = true,
                    TotalOrdersAmount = 800.00m,
                    TotalOrdersCount = 2
                }
            };

            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}