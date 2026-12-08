
using GymManegment_MVC.ViewModels.Members;

namespace GymManegment_MVC.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreatMemberAsync(CreatMemberViewModel model , CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id , CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id ,UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);



    }
}
