namespace SimulationBilet10.ViewModels.ProductViewModels
{
    public class ProductCreateVM
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Rating { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public IFormFile Image { get; set; } = null!;
    }
}
