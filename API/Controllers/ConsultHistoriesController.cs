using Consult.BL;
using Consult.BL.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Consult.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultHistoriesController : ControllerBase
    {
        private readonly IConsultHistoryBL _consultHistoryBL;
        public ConsultHistoriesController(IConsultHistoryBL consultHistoryBL)
        {
            _consultHistoryBL = consultHistoryBL;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ConsultHistoryDTO>> GetConsultHistories()
        {
            var consultHistories = _consultHistoryBL.GetConsultHistories();
            return Ok(consultHistories);
        }

        [HttpGet("{id:int}")]
        public ActionResult<ConsultHistoryDTO> GetById(int id)
        {
            var consultHistory = _consultHistoryBL.GetById(id);
            if (consultHistory == null)
            {
                return NotFound();
            }
            return Ok(consultHistory);
        }

        [HttpGet("consultHistory/{guestId}")]
        public IActionResult GetByGuestId(int guestId)
        {
            var result = _consultHistoryBL.GetConsultHistoryByGuestId(guestId);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ConsultHistoryInsertDTO consultHistoryInsertDTO)
        {
            if (consultHistoryInsertDTO == null)
            {
                return BadRequest("Consultation data is null.");
            }
            try
            {
                var result = _consultHistoryBL.AddConsultHistory(consultHistoryInsertDTO);
                return Ok(new
                {
                    message = "Consultation booked successfully.",
                    bookingCode = result.BookingCode,  // return the generated booking code here
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}/status-notes")]
        public IActionResult UpdateConsultHistory(int id, ConsultHistoryUpdateStatusNotesDTO consultHistoryUpdateDto)
        {
            if (consultHistoryUpdateDto == null)
                return BadRequest("Update data is null.");

            if (string.IsNullOrWhiteSpace(consultHistoryUpdateDto.Status) && string.IsNullOrWhiteSpace(consultHistoryUpdateDto.Notes))
                return BadRequest("At least one of 'Status' or 'Notes' must be provided.");

            try
            {
                //consultHistoryUpdateDto.ConsultId = id;

                //var result = _consultHistoryBL.UpdateConsultHistory(consultHistoryUpdateDto);
                var result = _consultHistoryBL.UpdateConsultHistory(id, consultHistoryUpdateDto.Notes, consultHistoryUpdateDto.Status);
                return Ok(new
                {
                    message = $"Consultation updated successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteConsultHistory(int id)
        {
            try
            {
                // Call the business logic layer to delete the consultation
                _consultHistoryBL.DeleteConsultHistory(id);  // No assignment needed here

                // Return a success message
                return Ok(new
                {
                    message = "Consultation deleted successfully."
                });
            }
            catch (ArgumentException ex)
            {
                // Handle specific error if the consultation was not found
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                // Handle any other exceptions and return a 500 error
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("Booking/{code}")]
        public IActionResult GetByBookingCode(string code)
        {
            try
            {
                var result = _consultHistoryBL.GetByBookingCode(code);
                if (result == null)
                    return NotFound("No consultation found with that booking code.");
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}