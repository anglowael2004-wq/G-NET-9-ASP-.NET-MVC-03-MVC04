using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public abstract class GymUser: BaseEntity  
    {

        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly dateofbirth { get; set; }
        public Gender gender { get; set; }
        public address Address { get; set; } = null!;
    }
    [Owned]
    public class address
    {
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public int buildnumber { get; set; }

    }
}
