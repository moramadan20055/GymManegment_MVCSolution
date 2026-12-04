using GymManegment_MVC.Entities;

namespace GymManegment_MVC.Repositories.Interfaces
{
    public interface IPlanRepository
    {

        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);


    

    }
}
