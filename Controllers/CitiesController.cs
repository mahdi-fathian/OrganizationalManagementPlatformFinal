using Microsoft.AspNetCore.Mvc;
using CityInfoAPI.Models;

namespace CityInfoAPI.Controllers
{
    [ApiController]
    [Route("api/cities")]
    public class CitiesController : ControllerBase
    {
        private static List<CityDto> _cities = new List<CityDto>
        {
            new CityDto
            {
                Id = 1,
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
                Id = 2,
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
                Id = 3,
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

        /// <summary>
        /// Get all cities
        /// </summary>
        /// <returns>List of all cities</returns>
        [HttpGet]
        public ActionResult<IEnumerable<CityDto>> GetCities()
        {
            return Ok(_cities);
        }

        /// <summary>
        /// Get a specific city by ID
        /// </summary>
        /// <param name="id">The city ID</param>
        /// <returns>The city with the specified ID</returns>
        [HttpGet("{id}")]
        public ActionResult<CityDto> GetCity(int id)
        {
            var city = _cities.FirstOrDefault(c => c.Id == id);
            
            if (city == null)
            {
                return NotFound($"City with ID {id} not found.");
            }
            
            return Ok(city);
        }

        /// <summary>
        /// Create a new city
        /// </summary>
        /// <param name="city">The city to create</param>
        /// <returns>The created city</returns>
        [HttpPost]
        public ActionResult<CityDto> CreateCity([FromBody] CityDto city)
        {
            if (city == null)
            {
                return BadRequest("City data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if city with same name already exists
            if (_cities.Any(c => c.Name.ToLower() == city.Name.ToLower()))
            {
                return Conflict($"A city with the name '{city.Name}' already exists.");
            }

            // Generate new ID
            city.Id = _cities.Max(c => c.Id) + 1;
            
            // Set default values if not provided
            if (city.EstablishedDate == default)
            {
                city.EstablishedDate = DateTime.UtcNow;
            }
            
            if (city.TouristRating == 0)
            {
                city.TouristRating = 5; // Default rating
            }

            _cities.Add(city);
            
            return CreatedAtAction(nameof(GetCity), new { id = city.Id }, city);
        }

        /// <summary>
        /// Update an existing city
        /// </summary>
        /// <param name="id">The city ID to update</param>
        /// <param name="updatedCity">The updated city data</param>
        /// <returns>No content if successful</returns>
        [HttpPut("{id}")]
        public ActionResult UpdateCity(int id, [FromBody] CityDto updatedCity)
        {
            if (updatedCity == null)
            {
                return BadRequest("City data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingCity = _cities.FirstOrDefault(c => c.Id == id);
            
            if (existingCity == null)
            {
                return NotFound($"City with ID {id} not found.");
            }

            // Check if another city with same name exists
            if (_cities.Any(c => c.Id != id && c.Name.ToLower() == updatedCity.Name.ToLower()))
            {
                return Conflict($"Another city with the name '{updatedCity.Name}' already exists.");
            }

            // Update the city properties
            existingCity.Name = updatedCity.Name;
            existingCity.Description = updatedCity.Description;
            existingCity.Population = updatedCity.Population;
            existingCity.Country = updatedCity.Country;
            existingCity.Region = updatedCity.Region;
            existingCity.Latitude = updatedCity.Latitude;
            existingCity.Longitude = updatedCity.Longitude;
            existingCity.EstablishedDate = updatedCity.EstablishedDate;
            existingCity.IsCapital = updatedCity.IsCapital;
            existingCity.TimeZone = updatedCity.TimeZone;
            existingCity.OfficialLanguage = updatedCity.OfficialLanguage;
            existingCity.Currency = updatedCity.Currency;
            existingCity.AreaKm2 = updatedCity.AreaKm2;
            existingCity.Mayor = updatedCity.Mayor;
            existingCity.Website = updatedCity.Website;
            existingCity.TouristRating = updatedCity.TouristRating;

            return NoContent();
        }

        /// <summary>
        /// Partially update a city
        /// </summary>
        /// <param name="id">The city ID to update</param>
        /// <param name="patch">The partial city data</param>
        /// <returns>No content if successful</returns>
        [HttpPatch("{id}")]
        public ActionResult PartialUpdateCity(int id, [FromBody] Dictionary<string, object> patch)
        {
            if (patch == null || !patch.Any())
            {
                return BadRequest("Patch data is required.");
            }

            var existingCity = _cities.FirstOrDefault(c => c.Id == id);
            
            if (existingCity == null)
            {
                return NotFound($"City with ID {id} not found.");
            }

            // Apply partial updates
            foreach (var kvp in patch)
            {
                var property = existingCity.GetType().GetProperty(kvp.Key);
                if (property != null && property.CanWrite)
                {
                    try
                    {
                        var convertedValue = Convert.ChangeType(kvp.Value, property.PropertyType);
                        property.SetValue(existingCity, convertedValue);
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Invalid value for property '{kvp.Key}'.");
                    }
                }
            }

            return NoContent();
        }

        /// <summary>
        /// Delete a city
        /// </summary>
        /// <param name="id">The city ID to delete</param>
        /// <returns>No content if successful</returns>
        [HttpDelete("{id}")]
        public ActionResult DeleteCity(int id)
        {
            var city = _cities.FirstOrDefault(c => c.Id == id);
            
            if (city == null)
            {
                return NotFound($"City with ID {id} not found.");
            }

            _cities.Remove(city);
            
            return NoContent();
        }

        /// <summary>
        /// Get cities by country
        /// </summary>
        /// <param name="country">The country name</param>
        /// <returns>List of cities in the specified country</returns>
        [HttpGet("bycountry/{country}")]
        public ActionResult<IEnumerable<CityDto>> GetCitiesByCountry(string country)
        {
            var cities = _cities.Where(c => c.Country?.ToLower() == country.ToLower()).ToList();
            
            if (!cities.Any())
            {
                return NotFound($"No cities found for country '{country}'.");
            }
            
            return Ok(cities);
        }

        /// <summary>
        /// Search cities by name
        /// </summary>
        /// <param name="name">The search term</param>
        /// <returns>List of cities matching the search term</returns>
        [HttpGet("search")]
        public ActionResult<IEnumerable<CityDto>> SearchCities([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Search term is required.");
            }

            var cities = _cities.Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();
            
            return Ok(cities);
        }
    }
}























