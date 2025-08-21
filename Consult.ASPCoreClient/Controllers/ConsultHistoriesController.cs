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
                DealerName = consultHistory.DealerCar?.Dealer?.DealerName ?? "N/A",
                SalesPersonName = consultHistory.SalesPerson?.FullName ?? "N/A",
                CarModel = consultHistory.DealerCar?.Car?.Model ?? "N/A",
                ConsultDate = consultHistory.ConsultDate
            };

            return View(consultHistoryUpdate);
        }

        // POST: ConsultHistories/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int id,  int ConsultId, string Notes, string Status)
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

                    if (updatedConsult != null)
                    {
                        TempData["SuccessMessage"] = "Consultation updated successfully.";
                        return RedirectToAction(nameof(Index));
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

            // If we got here, re-populate read-only fields because they are not posted back
            //var consultHistory = await _consultHistoryService.GetConsultHistoryByIdAsync(id);
            //if (consultHistory != null)
            //{
            //    consultHistoryUpdate.GuestName = consultHistory.Guest?.FullName ?? "N/A";
            //    consultHistoryUpdate.DealerName = consultHistory.DealerCar?.Dealer?.DealerName ?? "N/A";
            //    consultHistoryUpdate.SalesPersonName = consultHistory.SalesPerson?.FullName ?? "N/A";
            //    consultHistoryUpdate.CarModel = consultHistory.DealerCar?.Car?.Model ?? "N/A";
            //    consultHistoryUpdate.ConsultDate = consultHistory.ConsultDate;
            //}

            //return View(consultHistoryUpdate);
            return RedirectToAction("Edit", "ConsultHistories", id);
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


    }
}
