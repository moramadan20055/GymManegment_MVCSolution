using GymManegment_MVC.Contexts;
using GymManegment_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManegment_MVC.Repositories.Interfaces
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository (GymDbContext dbContext){
            this._dbContext = dbContext;
        }


        public async Task<bool> AnyAsyne(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
