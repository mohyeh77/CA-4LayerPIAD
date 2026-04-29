using Application.Features.Products.Queries.GetProducts;
using Domain.Aggregates.ProductAggregate;
using MediatR;
namespace Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(int ProductId): IRequest<ProductResponse?>;
