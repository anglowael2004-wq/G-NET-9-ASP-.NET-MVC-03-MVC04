using gym.dal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.fluntconifgurations
{
    public class Gymuserconifguration<t> : IEntityTypeConfiguration<t> where t : GymUser
    {
        public void Configure(EntityTypeBuilder<t> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);
            builder.Property(X => X.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("Email_Check", "Email LIKE '%@%'");
                tb.HasCheckConstraint("Phone_Check", "Phone LIKE '01%' AND LEN(Phone) = 11");
            });
            builder.OwnsOne(X => X.Address);

        }
    }
}
