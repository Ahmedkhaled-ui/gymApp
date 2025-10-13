using gymManamentDAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymManamentDAL.Data.configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T > where T : gymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)

        {

            builder.Property(x => x.Name).
                HasColumnType("varchar").HasMaxLength(50);

            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);

            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);

            builder.OwnsOne(x => x.Address, address =>
            {
                address.Property(x => x.street)
                .HasColumnType("varchar")
                .HasMaxLength(30)
                .HasColumnName("street");
                address.Property(x => x.city)
                .HasColumnType("varchar")
                .HasMaxLength(30)
                .HasColumnName("city");


            });

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("GymUser_EmailCheck", "Email Like '_%@_%._%'");
                x.HasCheckConstraint("GymUser_PhoneCheck", "Phone Like '01%' and Phone not Like '%[^0-9]%'");

            });

        }
    }
}
