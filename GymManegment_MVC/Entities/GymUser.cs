using GymManegment_MVC.Entities.Enums;

namespace GymManegment_MVC.Entities
{
    public class GymUser:BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }


        public Address Address { get; set; }


    }
}
