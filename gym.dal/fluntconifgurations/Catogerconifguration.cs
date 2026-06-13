using gym.dal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.fluntconifgurations
{
    public class Catogerconifguration: IEntityTypeConfiguration<Category>
    {

        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.categoryname).HasMaxLength(50);
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("getdate()");
            builder.HasData(
                new Category { id = 1, categoryname = "cardio" },
                   new Category { id = 2, categoryname = "strength" },
                   new Category { id = 3, categoryname = "flexibility" },
                   new Category   { id = 4, categoryname = "balance" });
        }
    }
}
