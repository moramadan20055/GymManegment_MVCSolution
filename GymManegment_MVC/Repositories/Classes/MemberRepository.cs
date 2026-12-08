using GymManegment_MVC.Contexts;
using GymManegment_MVC.Entities;
using GymManegment_MVC.Repositories.Interfaces;
using GymManegment_MVC.ViewModels.Members;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManegment_MVC.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbcontext;

        public MemberRepository (GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<int> AddMemberAsync(Member member, CancellationToken ct = default)
        {

            _dbcontext.Members.Add(member);
            return await SaveChanges(ct);


        }

        public async Task<bool> AnyAsyne(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync();
        }

    

        public async Task<Member?> GetMemberOfCurrentOrUpComingMemberShipAsync(int id, DateTime now, CancellationToken ct)
        {

            return await _dbcontext.Members.AsNoTracking()
                .Include(m => m.MemberShips
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)

                .FirstOrDefaultAsync(m => m.Id == id);
        }

        private async Task<int> SaveChanges(CancellationToken ct)
        {

            try
            {

                return await _dbcontext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"An error occurred while saving changes to the database: {ex.Message}");
                return 0;
            }
        
        
        
        }

    }
}
