namespace FreshCart.API.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public double PriceAfterDiscount { get; set; }
        public string ImageCover { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double RatingsAverage { get; set; }
        public int RatingsQuantity { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
    }
}
