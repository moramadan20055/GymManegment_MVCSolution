using AutoMapper;
using GymManegment_MVC.Entities;
using GymManegment_MVC.Repositories.Interfaces;
using GymManegment_MVC.Services.Interfaces;
using GymManegment_MVC.ViewModels.Members;

namespace GymManegment_MVC.Services.Classes
{
    public class MemberService : IMemberService  
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberService (IMemberRepository memberRepository, IMapper mapper, IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<bool> CreatMemberAsync(CreatMemberViewModel model, CancellationToken ct = default)
        {

            var isOldEnough = DateTime.Now.Year - model.DateOfBirth.Year >= 16;
            if (!isOldEnough)
                return false;
            if ( await _memberRepository.AnyAsyne(m => m.Email == model.Email, ct))
                return false;
            if ( await _memberRepository.AnyAsyne(m => m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);
            var result = await _memberRepository.AddMemberAsync(member, ct);
            return result > 0;



        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {

            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if (member is null)
                return false;
            var now = DateTime.Now;
            if ( await _memberShipRepository.AnyAsyne(ms => ms.MemberId == id && ms.EndDate > now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0; ;
            return result ;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {

            var members = await _memberRepository.GetAllMembersAsync(ct);
            //var membersViesModels = members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()
            //});

            var membersViewModels = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);

            return membersViewModels;

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {

            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberOfCurrentOrUpComingMemberShipAsync(id, now, ct);
            if (member is null)
            {
                return null;
            }

            //var viewModel = new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.City} - {member.Address.Street}",
            //    PlanName = memberShip?.Plan.Name,
            //    MemberShipStartDate = memberShip?.StartDate.ToShortDateString(),
            //    MembershipEndDate = memberShip?.EndDate.ToShortDateString(),
            //    MembershipStatus = memberShip is null ? null : 
            //    memberShip?.StartDate<= now ? "Active" : "UPComing"
            //};

            var viewModel  = _mapper.Map<Member, MemberDetailsViewModel>(member);
            var memberShip = member.MemberShips.FirstOrDefault();
            if (memberShip is not null)
            {

                viewModel.MembershipStatus = memberShip.StartDate <= now ? "Active" : "UPComing";
              

            }

            return viewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {

            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, ct:ct);

            if (member is null)
            {
                return null;
            }


            return _mapper.Map<UpdateMemberViewModel>(member);

        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {

            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);

            if (member is null)
                return false;
            
            if (await _memberRepository.AnyAsyne(m => m.Email == model.Email && m.Id != id, ct))
                return false;
            if (await _memberRepository.AnyAsyne(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;


            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;

        }
    }
}
