using MediatR;
using Template.Domain.Entity.Products.DataTransferObject;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Products.Command.AddProduct
{
    public class AddProductCommand : ProductDto, IRequest<ResponseModel<string>>
    {
    }
}
