using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.ViewModel
{
    public class Planviewmodel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int durationdays { get; set; }
        public decimal prices { get; set; }
        public bool isactived { get; set; } 
    }
}
