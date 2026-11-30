using GymManegment_MVC.Entities.Enums;

namespace GymManegment_MVC.Entities
{
    public class Trainer :GymUser
    {

        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }




        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();

        




    }
}
