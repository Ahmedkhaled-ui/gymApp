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
    public class SessionConfiguration : IEntityTypeConfiguration<Sessions>
    {
      

        public void Configure(EntityTypeBuilder<Sessions> builder)

        { 
            builder.HasOne(x=>x.Trainer)
                .WithMany(x => x.Sessions)
                .HasForeignKey(x => x.TrainerId);

            builder.HasOne(x => x.Category)
                   .WithMany(x => x.sessions)
                   .HasForeignKey(x => x.CategoryId);

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Session_Capacity", "Capacity Between 1 and 25");
    x.HasCheckConstraint("Session_EndDatechek", "EndDate > StartDate");
            });
        }
    }
}
