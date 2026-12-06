using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var viewModel = await _planService.GetPlanViewModelAsync(id, ct);

            if (viewModel is null)
            {
                TempData["ErrorMessage"] = "Plan Can't be Editable";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            //ModelState

            if (!ModelState.IsValid) return View(UpdatedPlan);

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Can not Update Plan, System issue";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof(Index));
        }
    }
}
