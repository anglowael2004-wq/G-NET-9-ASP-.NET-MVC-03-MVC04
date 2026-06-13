using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class applicationuser: IdentityUser
    {
        public string FirstName { get; set; } 
        public string LastName { get; set; } 
    }
}
