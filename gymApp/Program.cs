using gymManamentDAL.Data.Context;
using gymManamentDAL.Repositories.Classes;
using gymManamentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace gymApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            //long time in object 
            // builder.Services.AddSingleton<>(IRepository<> , Repository<>); // crerat only one time will app Run and shear [logging - cashing]
            //builder.Services.AddScoped<>();   //  creat per  request (such as http requset) [user information configuration setting]
            //builder.Services.AddTransient(); // creat object every time is requested is disposed as soon as it is no longger needed [statles(sratic class) - validators -mapper ]

            builder.Services.AddScoped<IunitOfWork, UnitOfWork>();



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
