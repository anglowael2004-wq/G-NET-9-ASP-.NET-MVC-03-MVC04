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
    public class Boohingconifgurtion : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(m=>m.id);
            builder.Property(m => m.CreatedAt).HasColumnName("Bookingdate").HasDefaultValueSql("getdate()");
            builder.HasKey(m => new { m.SessionId, m.MemberId });
        }
    }
}
