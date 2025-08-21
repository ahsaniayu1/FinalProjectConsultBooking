using Consult.BL;
using Consult.BL.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Consult.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealerCarsController : ControllerBase
    {
        private readonly IDealerCarBL _dealerCarBL;

        public DealerCarsController(IDealerCarBL dealerCarBL)
        {
            _dealerCarBL = dealerCarBL;
        }

        // GET: api/<DealerCarsController>
        [HttpGet]
        public IEnumerable<DealerCarDTO> Get()
        {
            var dealerCars = _dealerCarBL.GetAllDealerCars();
            return dealerCars;
        }

        // GET api/<DealerCarsController>/5
        [HttpGet("{id}")]
        public ActionResult<DealerCarDTO> Get(int id)
        {
            var dealerCar = _dealerCarBL.GetDealerCarById(id);
            if (dealerCar == null)
            {
                return NotFound($"DealerCar with ID {id} not found.");
            }
            return Ok(dealerCar);
        }

        [HttpGet("dealer/{dealerId}")]
        public IActionResult GetByDealerId(int dealerId)
        {
            var result = _dealerCarBL.GetDealerCarsByDealerId(dealerId);
            return Ok(result);
        }
    }
}
