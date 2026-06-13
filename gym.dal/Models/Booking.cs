using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class Booking:BaseEntity
    {
        public Session Session { get; set; } = default!;
        public int SessionId { get; set; }
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public bool isAttended { get; set; }
    }
}
