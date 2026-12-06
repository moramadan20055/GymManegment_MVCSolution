using GymManegment_MVC.Services.Interfaces;
using GymManegment_MVC.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManegment_MVC.Controllers
{
    public class MemberController: Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
       public async Task<IActionResult> Index(CancellationToken ct )
        {

            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);

           

        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetailsViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetailsViewModel is null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsViewModel);




        }



        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.CreatMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Member Creation Failed");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

    }
}
