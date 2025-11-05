using gymmanagementBLL;
using gymmanagementBLL.Servecies.Classes;
using gymmanagementBLL.Servecies.interfaces;
using gymManamentDAL.Data.Context;
using gymManamentDAL.Data.seeding;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Classes;
using gymManamentDAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));

            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<IBookingRepository, BookingRepository>();

            builder.Services.AddScoped<ImemberService, MemberServise>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<ItrainerService, TrainerService>();
            builder.Services.AddScoped<IplanService, PlanService>();
            builder.Services.AddScoped<IAccountService, AccountService>();

            //builder.Services.AddIdentity<IdentityUser, IdentityRole>()
            //.AddEntityFrameworkStores<GymDbContext>(); choose DbContext that we created

            builder.Services.AddIdentity<AppUser, IdentityRole>(opt =>
            {
                opt.Password.RequiredLength=8;
                opt.Password.RequireLowercase=true;
                //opt.Lockout.DefaultLockoutTimeSpan= TimeSpan.FromMinutes(15);

            })
                .AddEntityFrameworkStores<GymDbContext>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });


            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IAnaliytics, AnaliyticsService>();









            var app = builder.Build();

            #region DataSeeding

            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();


            DataSeeding.SeedData(dbContext);
            UserSeeding.seedUser( roleManager , userManager);

            #endregion
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
