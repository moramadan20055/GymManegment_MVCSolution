namespace GymManegment_MVC.ViewModels.Members
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }



    }
}
