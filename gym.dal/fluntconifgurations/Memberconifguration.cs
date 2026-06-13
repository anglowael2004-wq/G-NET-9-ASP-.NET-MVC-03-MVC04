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
    public class Memberconifguration: Gymuserconifguration<Member>, IEntityTypeConfiguration<Member>
    {

        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(n => n.CreatedAt).HasColumnName("joindate").HasDefaultValueSql("getdate()");



            base.Configure(builder);
        }
        
    }
}
