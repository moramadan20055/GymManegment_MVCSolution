using GymManegment_MVC.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManegment_MVC.Controllers
{
    public class PlanController : Controller
    {

        private GymDbContext dbContext = new GymDbContext();


        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
