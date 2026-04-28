using MediatR;
namespace Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuer(Guid ProductId): IRequest<ProductResponse?>;