using gymManamentDAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymManamentDAL.Data.configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Ignore(x => x.Id);
            builder.Property(x => x.createdAt)
                .HasColumnName("StartDate")
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Plan)
                .WithMany(x => x.MemberShips)
                .HasForeignKey(x => x.PlanId);

            builder.HasOne(x => x.Member)
                .WithMany(x => x.MemberShips)
                .HasForeignKey(x => x.MemberId);
            builder.Navigation(m => m.Member).AutoInclude();
            builder.Navigation(m => m.Plan).AutoInclude();

            builder.HasKey(x => new { x.MemberId, x.PlanId });

        }
    }


}
