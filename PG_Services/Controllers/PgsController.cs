using Business_Logic_Layer.DTO_s.PgDto_s;
using Business_Logic_Layer.Interface;
using Microsoft.AspNetCore.Mvc;

namespace PG_Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PgsController : ControllerBase
    {
        private readonly IPgServices _pgService;
        private readonly ILogger<PgsController> _logger;

        public PgsController(IPgServices pgService, ILogger<PgsController> logger)
        {
            _pgService = pgService;
            _logger = logger;
        }

        /// <summary>
        /// Get all PGs
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PgResponceDto>>> GetAllPgs()
        {
            try
            {
                _logger.LogInformation("Getting all PGs");
                var pgs = await _pgService.GetPgResponces();
                return Ok(pgs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all PGs");
                return StatusCode(500, new { message = "An error occurred while retrieving PGs" });
            }
        }

        /// <summary>
        /// Get a specific PG by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PgResponceDto>> GetPgById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "PG ID must be greater than 0" });

                var pgs = await _pgService.GetPgResponces();
                var pg = pgs.FirstOrDefault(p => p.Id == id);

                if (pg == null)
                    return NotFound(new { message = $"PG with ID {id} not found" });

                _logger.LogInformation($"Retrieved PG with ID {id}");
                return Ok(pg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting PG with ID {id}");
                return StatusCode(500, new { message = "An error occurred while retrieving the PG" });
            }
        }

        /// <summary>
        /// Create a new PG
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PgResponceDto>> CreatePg([FromBody] PgCreateDto pgCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Validate required fields
                if (string.IsNullOrWhiteSpace(pgCreateDto.Name))
                    return BadRequest(new { message = "PG name is required" });

                if (pgCreateDto.OwnerId <= 0)
                    return BadRequest(new { message = "Owner ID must be greater than 0" });

                var pgResponceDto = new PgResponceDto
                {
                    Name = pgCreateDto.Name,
                    Address = pgCreateDto.Address,
                    City = pgCreateDto.City,
                    Pincode = pgCreateDto.Pincode,
                    OwnerId = pgCreateDto.OwnerId,
                    RentDueDay = pgCreateDto.RentDueDay,
                    ElectricityRatePerUnit = pgCreateDto.ElectricityRatePerUnit,
                    LateFeePerDay = pgCreateDto.LateFeePerDay,
                    ContactPhone = pgCreateDto.ContactPhone
                };

                var createdPg = await _pgService.CreatePgAsync(pgResponceDto);
                _logger.LogInformation($"Created new PG with ID {createdPg.Id}");
                return CreatedAtAction(nameof(GetPgById), new { id = createdPg.Id }, createdPg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PG");
                return StatusCode(500, new { message = "An error occurred while creating the PG" });
            }
        }
    }
}
