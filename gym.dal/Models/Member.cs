using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class Member:GymUser
    {
        public string? photo { get; set; }
        public Healtyrecord healtyrecord { get; set; } = default!;
        public ICollection<MeberShip> meberShips { get; set; }= default!; 
        public ICollection<Booking> bookings { get; set; }= default!;
        public DateTime membershipenddate { get; set; }
    }
}
