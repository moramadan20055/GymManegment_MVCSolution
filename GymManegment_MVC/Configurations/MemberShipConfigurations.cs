using GymManegment_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManegment_MVC.Configurations
{
    public class MemberShipConfigurations:IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {

            builder.HasKey(x=>x.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Member).WithMany(x => x.MemberShips).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Plan).WithMany(x => x.MemberShips).HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);

        }
    
    }
}
