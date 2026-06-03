using MediatR;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Products.Command.AddProduct
{
    public class AddProductCommandHandler : IRequestHandler<AddProductCommand, ResponseModel<string>>
    {
        public Task<ResponseModel<string>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
