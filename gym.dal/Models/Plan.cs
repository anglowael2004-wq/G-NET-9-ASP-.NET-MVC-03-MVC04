using gym.dal.Models;

namespace gym.Pl.Models
{
    public class Plan: BaseEntity
    {
       
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int durationdays { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MeberShip> meberShips { get; set; } = default!;
     
    }
}
