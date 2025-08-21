using Consult.BL;
using Consult.BL.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Consult.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestBL _guestBL;
        public GuestsController(IGuestBL guestBL)
        {
            _guestBL = guestBL;
        }

        [HttpGet]
        public IEnumerable<GuestDTO> Get()
        {
            var guests = _guestBL.GetGuests();
            return guests;
        }

        // POST api/<GuestsController>
        [HttpPost]
        public ActionResult<DealerCarDTO> Post(GuestInsertDTO guestInsertDTO)
        {
            try
            {
                if (guestInsertDTO == null)
                {
                    throw new ArgumentNullException(nameof(guestInsertDTO), "Field cannot be null.");
                }
                var addedGuest = _guestBL.AddGuest(guestInsertDTO);
                if (addedGuest == null)
                {
                    return BadRequest("Failed to add guest.");
                }
                return CreatedAtAction(nameof(Get), new { id = addedGuest.GuestId }, addedGuest);
            }
            catch (ArgumentException aEx)
            {
                return BadRequest($"Error adding guest: {aEx.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error adding guest: {ex.Message}");
            }
        }
    }
}
