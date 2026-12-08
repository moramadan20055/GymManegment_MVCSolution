using GymManegment_MVC.Contexts;
using GymManegment_MVC.Entities;
using GymManegment_MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManegment_MVC.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        //private readonly GymDbContext _dbContext = new GymDbContext();
        public PlanRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
            return await _dbContext.SaveChangesAsync(ct);

            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine($"ex");
                return 0;
            }
        }
    }
}
