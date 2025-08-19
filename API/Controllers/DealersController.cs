using Consult.BL;
using Consult.BL.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Consult.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealersController : ControllerBase
    {
        private readonly IDealerBL _dealerBL;
        public DealersController(IDealerBL dealerBL)
        {
            _dealerBL = dealerBL;
        }

        [HttpGet]
        public ActionResult<IEnumerable<DealerDTO>> GetDealers()
        {
            var dealers = _dealerBL.GetDealers();
            return Ok(dealers);
        }

        [HttpGet("{id}")]
        public ActionResult<DealerDTO> GetDealer(int id)
        {
            var dealer = _dealerBL.GetById(id);
            if (dealer == null)
            {
                return NotFound();
            }
            return Ok(dealer);
        }
    }
}
