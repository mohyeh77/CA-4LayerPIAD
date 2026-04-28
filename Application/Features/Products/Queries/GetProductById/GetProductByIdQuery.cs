using MediatR;
namespace Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid ProductId): IRequest<ProductResponse?>;