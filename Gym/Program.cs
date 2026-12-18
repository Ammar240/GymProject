using Gym.Contexts;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // DI Container 
            builder.Services.AddScoped<IPlanRepository, PlanRepository>(); // when any class asks for object of class that implements IPlanRepository --> inject it 

            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();

            //builder.Services.AddScoped<GymDbContext>();

            // inject object of GymDBContext when asked for
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                // send these configuration with the object when creating it
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            }); 


            // How to add objects to DI Contaner
                //Built-in service ---> buildto-in function  (MVC service)
                //Library service  ---> Extenton Method Inside the package (AddDbContext service)
                //User-defined Service
                    //AddScoped 
                    //AddSingleton
                    //AddTrainsient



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
