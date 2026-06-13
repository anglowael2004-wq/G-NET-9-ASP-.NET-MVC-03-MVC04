using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class Session: BaseEntity
    {
        public string description { get; set; } = null!;
        public int capacity { get; set; }
        public DateTime starttime { get; set; }
        public DateTime endtime { get; set; }
        public Trianer Traner { get; set; } = default!;
        public int TranerId { get; set; } 
        public Category Category { get; set; } = default!;
        public int categoryId { get; set; }
        public ICollection<Booking> bookings { get; set; }= default!;
    }
}
