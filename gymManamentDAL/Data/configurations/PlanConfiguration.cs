using gymManamentDAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymManamentDAL.Data.configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plans>
    {
        public void Configure(EntityTypeBuilder<Plans> builder)
        {
            builder.Property(x=>x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasColumnType("varchar")
                .HasMaxLength(200);

            builder.Property(x => x.Price)
                .HasColumnType("decimal")
                .HasPrecision(10,2);

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Plan_DurationDay", "DurationDay Between 1 and 365");

            });
                
                
                }
    }
}
