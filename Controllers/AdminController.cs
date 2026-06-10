using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VINTA_VIP_Module.Services;
using VINTA_VIP_Module.ViewModels;

namespace VINTA_VIP_Module.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly AdminService _adminService;

        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var admins = string.IsNullOrWhiteSpace(search)
                ? await _adminService.GetAllAdmins()
                : await _adminService.SearchAdmins(search);

            ViewBag.SearchQuery = search;
            return View(admins);
        }

        public IActionResult Register()
        {
            return View(new AdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(AdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _adminService.CreateAdmin(model);
                TempData["SuccessMessage"] = "Admin registered successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var admin = await _adminService.GetAdminById(id);
            if (admin == null)
            {
                TempData["ErrorMessage"] = "Admin not found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new AdminViewModel
            {
                Id = admin.Id,
                FirstName = admin.FirstName,
                MiddleName = admin.MiddleName,
                LastName = admin.LastName,
                Username = admin.Username,
                Status = admin.Status
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.Remove(nameof(model.Password));
                ModelState.Remove(nameof(model.RetypePassword));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _adminService.UpdateAdmin(id, model);
                TempData["SuccessMessage"] = "Admin updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _adminService.DeleteAdmin(id);
                TempData["SuccessMessage"] = "Admin deleted successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Search(string query)
        {
            var admins = await _adminService.SearchAdmins(query);
            return Json(admins);
        }
    }
}
