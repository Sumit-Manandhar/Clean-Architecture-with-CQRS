namespace Template.Domain.Entity.Products.DataTransferObject
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid? BrandCategoryId { get; set; }
        public Guid CategoryId { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Discountable { get; set; }
        public int Status { get; set; }
        public int TotalStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int ViewCount { get; set; }
        public bool IsGlobal { get; set; } = true;
        public bool IsFeatured { get; set; }
        public Guid? CreatedBy { get; set; }

    }
}
