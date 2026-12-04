using GymManegment_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Reflection;

namespace GymManegment_MVC.Contexts
{
    public class GymDbContext:DbContext
    {

        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {


        }

        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=True");
        //}

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

           public DbSet<Member> Members { get; set; }
           public DbSet<Trainer> Trainers { get; set; }     

            public DbSet<MemberShip> MemberShips { get; set; }

        public DbSet<Plan> Plans { get; set; }

        public DbSet<Session> Sessions { get; set; }


    }
    }

