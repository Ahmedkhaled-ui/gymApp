using gymManamentDAL.Entites;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace gymManamentDAL.Data.Context
{
    public class GymDbContext : IdentityDbContext<AppUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        { 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            modelBuilder.Entity<AppUser>()
                .Property(u => u.FirstName)
                .HasColumnType("varchar")
                .HasMaxLength(36);


            modelBuilder.Entity<AppUser>().Property(u=>u.LastName)
                .HasColumnType("varchar")
                .HasMaxLength(36);
            base.OnModelCreating(modelBuilder);

        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plans> Plans { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Sessions> Sessions { get; set; }




    }
}
