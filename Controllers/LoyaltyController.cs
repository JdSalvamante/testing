using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VINTA_VIP_Module.Services;
using VINTA_VIP_Module.ViewModels;

namespace VINTA_VIP_Module.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class LoyaltyController : Controller
    {
        private readonly LoyaltyService _loyaltyService;

        public LoyaltyController(LoyaltyService loyaltyService)
        {
            _loyaltyService = loyaltyService;
        }

        public async Task<IActionResult> Index()
        {
            var pointsConversion = await _loyaltyService.GetPointsConversion();
            var tiers = await _loyaltyService.GetAllTiers();

            ViewBag.PointsConversion = pointsConversion;
            ViewBag.Tiers = tiers;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePointsConversion(LoyaltyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid points conversion data.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _loyaltyService.UpdatePointsConversion(model.Amount, model.EquivalentPoints);
                TempData["SuccessMessage"] = "Points conversion updated successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetTiers()
        {
            var tiers = await _loyaltyService.GetAllTiers();
            return Json(tiers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTier(LoyaltyViewModel model)
        {
            if (!ModelState.IsValid || !model.TierId.HasValue)
            {
                return BadRequest("Invalid tier data.");
            }

            try
            {
                await _loyaltyService.UpdateTier(
                    model.TierId.Value,
                    model.TierName ?? string.Empty,
                    model.CreditLimit,
                    model.DiscountPercentage);
                return Json(new { success = true, message = "Tier updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> GetCustomerPoints()
        {
            var customers = await _loyaltyService.GetCustomerPoints();
            return Json(customers);
        }
    }
}
