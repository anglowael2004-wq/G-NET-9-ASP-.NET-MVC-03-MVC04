using gym.Pl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class MeberShip:BaseEntity
    {
        public Member Member { get; set; } = default!;
        public int MeberId { get; set; }    
        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }
        public DateTime Enddate { get; set; }
        public string Status => Enddate > DateTime.Now ? "Active" : "EXpird";
            public bool Isactive =>Enddate > DateTime.Now;
    }
}
