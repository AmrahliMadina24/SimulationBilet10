using SimulationBilet10.Models.Common;

namespace SimulationBilet10.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = [];
    }
}
