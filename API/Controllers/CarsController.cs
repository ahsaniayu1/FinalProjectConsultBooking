using Consult.BL;
using Consult.BL.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Consult.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly ICarBL _carBL;
        public CarsController(ICarBL carBL)
        {
            _carBL = carBL;
        }

        [HttpGet]
        public ActionResult<IEnumerable<CarDTO>> GetCars()
        {
            var cars = _carBL.GetCars();
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public ActionResult<CarDTO> GetCarById(int id)
        {
            var car = _carBL.GetById(id);
            if (car == null)
            {
                return NotFound();
            }
            return Ok(car);
        }

        [HttpGet("BySearch")]
        public ActionResult<IEnumerable<CarDTO>> GetCarsBySearch(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return BadRequest("Search term cannot be empty.");
            }

            var cars = _carBL.GetCarsBySearch(search);
            return Ok(cars);
        }
    }
}