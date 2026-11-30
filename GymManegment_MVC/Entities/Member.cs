namespace GymManegment_MVC.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public ICollection<MemberShip> MemberShips { get; set; } = new HashSet<MemberShip>();
    }
}
