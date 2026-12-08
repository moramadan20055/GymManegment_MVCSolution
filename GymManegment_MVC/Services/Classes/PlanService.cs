using AutoMapper;
using GymManegment_MVC.Repositories;
using GymManegment_MVC.Repositories.Interfaces;
using GymManegment_MVC.Services.Interfaces;
using GymManegment_MVC.ViewModels.Plans;

namespace GymManegment_MVC.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public  PlanService(IPlanRepository planRepository , IMemberShipRepository memberShipRepository , IMapper _mapper)
        {
            _planRepository = planRepository;
            this._memberShipRepository = memberShipRepository;
            this._mapper = _mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            //var plansViewModels = plans.Select(p => new PlanViewModel()
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Description = p.Description,
            //    DurationDays = p.DurationDays,
            //    Price = p.Price,
            //    IsActive = p.IsActive

            //}).OrderBy(p => p.Name);
            var plansViewModels = _mapper
    .Map<IEnumerable<PlanViewModel>>(plans)
    .OrderBy(p => p.Name);
            return plansViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }
            if (await HasCurrentMemberShipAsync(id,ct))
            {
                return null;


            }
            //TempData["SuccessMessage"] = "Edited Successfully";
            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        private async Task<bool> HasCurrentMemberShipAsync(int id, CancellationToken ct = default)
        {
            var hasCurrentmemberShipAsync = await _memberShipRepository.AnyAsyne(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            return hasCurrentmemberShipAsync;
        }

        public async Task<bool> UpdatePlanAsync(
            int id,
            UpdatePlanViewModel model,
            CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMemberShipAsync(id, ct))
                return false;

            _mapper.Map(model, plan);

            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
        public async Task<bool> ToggleActivationStatusAsync(int id, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetPlanByIdAsync(id ,ct);

            if (plan is null || plan.IsActive && await HasCurrentMemberShipAsync(id,ct) )
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;

            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;



        }
    }
}
