using GymManegment_MVC.Entities;
using System.Linq.Expressions;

namespace GymManegment_MVC.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {

        Task<bool> AnyAsyne(Expression<Func<MemberShip,bool>> predicate, CancellationToken ct = default);

    }
}
