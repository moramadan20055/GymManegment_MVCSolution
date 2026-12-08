using GymManegment_MVC.Contexts;
using GymManegment_MVC.Entities;
using GymManegment_MVC.Repositories;
using GymManegment_MVC.Repositories.Interfaces;
using GymManegment_MVC.Services.Interfaces;
using GymManegment_MVC.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManegment_MVC.Controllers
{
    public class PlanController : Controller
    {
    
        private readonly IPlanService _planService;

        //private GymDbContext dbContext = new GymDbContext();
        //private readonly IPlanRepository _planRepository = new PlanRepository();
        public PlanController(IPlanService planService)
        {
    
            _planService = planService;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //var plans = await _planRepository.GetAllAsync(ct);
            //var plansViewModels = plans.Select(p => new PlanViewModel()
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Description = p.Description,
            //    DurationDays = p.DurationDays,
            //    Price = p.Price,
            //    IsActive = p.IsActive

            //});

            var plansViewModels = await _planService.GetAllPlansAsync(ct);
            return View(plansViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            //var plan = await _planRepository.GetPlanByIdAsync(id);
            //if (plan is null || !plan.IsActive)
            //{
            //    TempData["ErrorMessage"] = "This Plan Cannot Be Edited";
            //    return RedirectToAction(nameof(Index));
            //}
            //var hasCurrentmemberShipAsync = await _memberShipRepository.AnyAsyne(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            //if (hasCurrentmemberShipAsync)
            //{
            //    TempData["ErrorMessage"] = "This Plan Cannot be Edited";
            //    return RedirectToAction(nameof(Index));

            //}
            ////TempData["SuccessMessage"] = "Edited Successfully";
            //var planViewModel = new UpdatePlanViewModel
            //{
            //    PlanName = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price
            //};
            var planViewModel = await _planService.GetPlanToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
             

        }

        [HttpPost]
         public async Task<IActionResult> Edit([FromRoute]int id , UpdatePlanViewModel updatedPlan , CancellationToken ct = default)
            {

            //if (!ModelState.IsValid)
            //{
            //    return View(updatedPlan);
            //}

            //var plan = await _planRepository.GetPlanByIdAsync(id);
            //if (plan is null || !plan.IsActive)
            //{
            //    TempData["ErrorMessage"] = "This Plan Cannot Be Edited";
            //    return RedirectToAction(nameof(Index));
            //}
            //var hasCurrentmemberShipAsync = await _memberShipRepository.AnyAsyne(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            //if (hasCurrentmemberShipAsync)
            //{
            //    TempData["ErrorMessage"] = "This Plan Cannot be Edited";
            //    return RedirectToAction(nameof(Index));

            //}

            //plan.Price = updatedPlan.Price; 
            //plan.DurationDays = updatedPlan.DurationDays;
            //plan.Description = updatedPlan.Description;

            //var result = await _planRepository.UpdateAsync(ct);
            //if(result > 0)
            //{
            //    TempData["SuccessMessage"] = "Edited Successfully";
            //    return RedirectToAction(nameof(Index));
            //}
            //else
            //{
            //    ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            //    return View(plan);
            //}


            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Edited Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                return View(updatedPlan);
            }



        }



        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationStatusAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan activation status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update plan activation status.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
