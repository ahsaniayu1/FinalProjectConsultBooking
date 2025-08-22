using Consult.ASPCoreClient.Models;
using Consult.ASPCoreClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Consult.ASPCoreClient.Controllers
{
    public class ConsultHistoriesController : Controller
    {
        private readonly IConsultHistoryService _consultHistoryService;
        private readonly IDealerCarService _dealerCarService;
        public ConsultHistoriesController(IConsultHistoryService consultHistoryService, IDealerCarService dealerCarService)
        {
            _consultHistoryService = consultHistoryService;
            _dealerCarService = dealerCarService;
        }
        // GET: ConsultHistories
        public async Task<IActionResult> Index()
        {
            var consultHistories = await _consultHistoryService.GetAllConsultHistoriesAsync();
            return View(consultHistories);
        }
        // GET: ConsultHistories/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var consultHistory = await _consultHistoryService.GetConsultHistoryByIdAsync(id);
            if (consultHistory == null)
            {
                return NotFound();
            }
            return View(consultHistory);
        }

        [HttpPost]
        public async Task<ActionResult> Create(ConsultHistoryInsert consultHistoryInsert)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var consultHistory = await _consultHistoryService.CreateConsultHistoryAsync(consultHistoryInsert);
                    if (consultHistory != null)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                return View(consultHistoryInsert);
            }
            catch
            {
                return View();
            }
        }

        // GET: ConsultHistories/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var consultHistory = await _consultHistoryService.GetConsultHistoryByIdAsync(id);
            if (consultHistory == null)
            {
                return NotFound();
            }

            var consultHistoryUpdate = new ConsultHistoryUpdate
            {
                ConsultId = consultHistory.ConsultId,
                Status = consultHistory.Status,
                Notes = consultHistory.Notes,

                // Read-only fields to display in the form
                GuestName = consultHistory.Guest?.FullName ?? "N/A",
                DealerName = consultHistory.SalesPerson?.Dealer?.DealerName ?? "N/A",
                SalesPersonName = consultHistory.SalesPerson?.FullName ?? "N/A",
                CarModel = consultHistory.Car?.Model ?? "N/A",
                ConsultDate = consultHistory.ConsultDate
            };

            return View(consultHistoryUpdate);
        }

        // POST: ConsultHistories/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id, int ConsultId, string Notes, string Status)
        {
            if (id != ConsultId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var updatedConsult = await _consultHistoryService.UpdateConsultHistoryAsync(id, Notes, Status);

                    // ✅ Refetch full consult WITH navigation properties
                    var fullConsult = await _consultHistoryService.GetConsultHistoryByIdAsync(id);

                    if (fullConsult != null)
                    {
                        var consultHistoryUpdate = new ConsultHistoryUpdate
                        {
                            ConsultId = fullConsult.ConsultId,
                            Status = fullConsult.Status,
                            Notes = fullConsult.Notes,

                            GuestName = fullConsult.Guest?.FullName ?? "N/A",
                            DealerName = fullConsult.SalesPerson?.Dealer?.DealerName ?? "N/A",
                            SalesPersonName = fullConsult.SalesPerson?.FullName ?? "N/A",
                            CarModel = fullConsult.Car?.Model ?? "N/A",
                            ConsultDate = fullConsult.ConsultDate
                        };

                        ViewBag.SuccessMessage = "Consultation updated successfully.";
                        return View(consultHistoryUpdate);
                    }

                    else
                    {
                        ModelState.AddModelError("", "Update failed. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving: " + ex.Message);
                }
            }

            // Return view with partial model to show validation errors on failed edit
            var fallbackModel = new ConsultHistoryUpdate
            {
                ConsultId = ConsultId,
                Notes = Notes,
                Status = Status
            };

            return View(fallbackModel);
        }


        public async Task<ActionResult> Delete(int id)
        {
            var consultHistory = await _consultHistoryService.GetConsultHistoryByIdAsync(id);
            if (consultHistory == null)
            {
                return NotFound();
            }

            return View(consultHistory);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _consultHistoryService.DeleteConsultHistoryAsync(id);
                TempData["SuccessMessage"] = "Consultation deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting consultation: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        // 1. GET: ConsultHistories/Search
        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        // 2. POST: ConsultHistories/Search
        [HttpPost]
        public async Task<IActionResult> Search(string bookingCode)
        {
            if (string.IsNullOrWhiteSpace(bookingCode))
            {
                ModelState.AddModelError("", "Please enter a booking code.");
                return View();
            }

            var consultHistory = await _consultHistoryService.GetConsultHistoryByBookingCodeAsync(bookingCode);

            if (consultHistory == null)
            {
                ModelState.AddModelError("", $"No consult history found for booking code '{bookingCode}'.");
                return View();
            }

            // Redirect to the standard Edit action by ConsultId
            return RedirectToAction("Edit", new { id = consultHistory.ConsultId });
        }


        //// 3. GET: ConsultHistories/EditByBookingCode?bookingCode=XXX
        //[HttpGet]
        //public async Task<IActionResult> EditByBookingCode(string bookingCode)
        //{
        //    if (string.IsNullOrEmpty(bookingCode))
        //        return BadRequest();

        //    var consultHistory = await _consultHistoryService.GetConsultHistoryByBookingCodeAsync(bookingCode);

        //    if (consultHistory == null)
        //        return NotFound();

        //    var consultHistoryUpdate = new ConsultHistoryUpdate
        //    {
        //        ConsultId = consultHistory.ConsultId,
        //        Status = consultHistory.Status,
        //        Notes = consultHistory.Notes,

        //        GuestName = consultHistory.Guest?.FullName ?? "N/A",
        //        DealerName = consultHistory.SalesPerson?.Dealer?.DealerName ?? "N/A",
        //        SalesPersonName = consultHistory.SalesPerson?.FullName ?? "N/A",
        //        CarModel = consultHistory.Car?.Model ?? "N/A",
        //        ConsultDate = consultHistory.ConsultDate
        //    };

        //    return View("Edit", consultHistoryUpdate);  // Reuse your existing Edit.cshtml view
        //}

        //// 4. POST: ConsultHistories/EditByBookingCode?bookingCode=XXX
        //[HttpPost]
        //public async Task<IActionResult> EditByBookingCode(string bookingCode, ConsultHistoryUpdate model)
        //{
        //    if (bookingCode != model.BookingCode)
        //    {
        //        return BadRequest("Booking code mismatch.");
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        // Preserve bookingCode in route for re-render
        //        return View("Search", model);
        //    }

        //    if (model.ConsultId <= 0)
        //    {
        //        return BadRequest("Invalid Consult ID.");
        //    }

        //    try
        //    {
        //        var updatedConsult = await _consultHistoryService.UpdateConsultHistoryAsync(model.ConsultId, model.Notes, model.Status);

        //        if (updatedConsult != null)
        //        {
        //            TempData["SuccessMessage"] = "Consultation updated successfully.";
        //            return RedirectToAction(nameof(Index));
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("", "Update failed. Please try again.");
        //            return View("Search", model); // You were using Edit, but this is from Search
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", "An error occurred while saving: " + ex.Message);
        //        return View("Search", model);
        //    }
        //}


    }
}
