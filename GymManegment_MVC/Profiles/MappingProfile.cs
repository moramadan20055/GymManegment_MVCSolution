using AutoMapper;
using GymManegment_MVC.Entities;
using GymManegment_MVC.ViewModels.Members;
using GymManegment_MVC.ViewModels.Plans;

namespace GymManegment_MVC.Profiles
{
    public class MappingProfile:Profile
    {
        
        public MappingProfile()
        {
        
        MappingMember();
            MappingPlan();
        }


        private void MappingMember()
        {

            CreateMap<Member,MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.City} - {src.Address.Street}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberShips.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus , opt => opt.Ignore());



            CreateMap<CreatMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
            CreateMap<Member,UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });







        }

        private void MappingPlan()
        {
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>()
    .ForMember(dest => dest.PlanName,
        opt => opt.MapFrom(src => src.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
    .ForMember(dest => dest.Name,
        opt => opt.MapFrom(src => src.PlanName));
        }
    }
}
