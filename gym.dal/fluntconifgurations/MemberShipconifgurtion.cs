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
    public class MemberShipconifgurtion : IEntityTypeConfiguration<MeberShip>
    {
        public void Configure(EntityTypeBuilder<MeberShip> builder)
        {
           builder.HasKey(x=>x.id);
            builder.Property(x => x.CreatedAt).HasColumnName("Stratdate").HasDefaultValueSql("GETDATE()");
        }
    }
}
