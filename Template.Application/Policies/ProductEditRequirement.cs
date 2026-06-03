namespace Template.Application.Policies
{
    public class ProductEditRequirement
    {
        public string ProductCreatorId { get; }

        public ProductEditRequirement(string productCreatorId)
        {
            ProductCreatorId = productCreatorId;
        }
    }
}
