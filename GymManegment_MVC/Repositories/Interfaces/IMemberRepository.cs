using GymManegment_MVC.Entities;
using GymManegment_MVC.ViewModels.Members;
using System.Linq.Expressions;

namespace GymManegment_MVC.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberOfCurrentOrUpComingMemberShipAsync(int id ,DateTime now, CancellationToken ct);

        Task<bool> AnyAsyne(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> AddMemberAsync(Member member, CancellationToken ct = default);

        //Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Member member, CancellationToken ct = default);

    }
}
