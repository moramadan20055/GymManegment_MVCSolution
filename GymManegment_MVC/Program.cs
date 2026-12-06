using GymManegment_MVC.Contexts;
using GymManegment_MVC.Profiles;
using GymManegment_MVC.Repositories.Classes;
using GymManegment_MVC.Repositories.Interfaces;
using GymManegment_MVC.Services.Classes;
using GymManegment_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManegment_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            //regiter services in DB injection container
            builder.Services.AddDbContext<GymDbContext >(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IPlanRepository,PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository,MemberShipRepository>();
            builder.Services.AddScoped<IMemberRepository,MemberRepository>();
            builder.Services.AddScoped<IPlanService,PlanService>();
            builder.Services.AddScoped<IMemberService,MemberService>();
            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
