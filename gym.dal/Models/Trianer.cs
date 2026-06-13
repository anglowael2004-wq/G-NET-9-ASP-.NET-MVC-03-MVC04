using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class Trianer : GymUser
    {
        public Specialty specialty { get; set; }
        public ICollection<Session> sessions { get; set; } = default!;
    }
}
