using GymManegment_MVC.Contexts;
using GymManegment_MVC.Entities;
using GymManegment_MVC.Repositories;
using GymManegment_MVC.Repositories.Interfaces;
using GymManegment_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManegment_MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        //private GymDbContext dbContext = new GymDbContext();
        //private readonly IPlanRepository _planRepository = new PlanRepository();
        public PlanController(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            this._planRepository = planRepository;
            this._memberShipRepository = memberShipRepository;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive

            });
            return View(plansViewModels);
        }


        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentmemberShipAsync = await _memberShipRepository.AnyAsyne(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentmemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Edited";
                return RedirectToAction(nameof(Index));

            }
            //TempData["SuccessMessage"] = "Edited Successfully";
            var planViewModel = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planViewModel);
             

        }

        [HttpPost]
         public async Task<IActionResult> Edit([FromRoute]int id , UpdatePlanViewModel updatedPlan , CancellationToken ct = default)
            {

            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentmemberShipAsync = await _memberShipRepository.AnyAsyne(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentmemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Edited";
                return RedirectToAction(nameof(Index));

            }

            plan.Price = updatedPlan.Price; 
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;

            var result = await _planRepository.UpdateAsync(ct);
            if(result > 0)
            {
                TempData["SuccessMessage"] = "Edited Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                return View(plan);
            }



        }
    }
}
