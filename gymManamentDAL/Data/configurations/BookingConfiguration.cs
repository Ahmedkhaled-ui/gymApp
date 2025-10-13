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
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(x => x.Id);

            builder.Property(x => x.createdAt)
                .HasColumnName("BookingDate")
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x=>x.Session)
                .WithMany(x=>x.Bookings)
                .HasForeignKey(x=>x.SessionId);

            builder.HasOne(x => x.Member)
                .WithMany(x => x.MemberSession)
                .HasForeignKey(x => x.MemberId);

            builder.HasKey(x=> new { x.MemberId, x.SessionId });

        }
    }
}
