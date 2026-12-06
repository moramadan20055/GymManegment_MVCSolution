using GymManegment_MVC.ViewModels.Plans;

namespace GymManegment_MVC.Services.Interfaces
{
    public interface IPlanService
    {

        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id , CancellationToken ct = default);
        
        Task<bool> UpdatePlanAsync(int id,UpdatePlanViewModel model, CancellationToken ct = default);

        Task<bool> ToggleActivationStatusAsync(int id , CancellationToken ct = default);
    }
}
