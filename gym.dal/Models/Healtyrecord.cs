using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class Healtyrecord: BaseEntity
    {
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        public string bloodtype { get; set; } = null!;
        public string notes { get; set; } = null!;
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
    }
}
