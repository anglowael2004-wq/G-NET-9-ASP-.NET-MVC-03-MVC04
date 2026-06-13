using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.ViewModel.Memberviewmodel
{
    public class MemberVIew
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int id { get; set; }
        public string? Photo { get; set; }
        public string gender { get; set; }
        public string? birthdate { get; set; }
        public string? address { get; set; }
        public string? planname { get; set; }
        public string? membershipstratdate { get; set; }
        public string? membershipenddate { get; set; }
    }
}
