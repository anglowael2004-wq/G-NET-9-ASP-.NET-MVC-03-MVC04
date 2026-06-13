using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Models
{
    public class Category: BaseEntity
    {
        public string categoryname { get; set; } = null!;
        public ICollection<Session> sessions { get; set; } = default!;
    }
}
