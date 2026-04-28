using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Aggregates.ProductAggregate;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Products.Queries.GetProductById;

public class GetProductByIdHandler(IProductRepository repository) : IRequestHandler<GetProductByIdQuer, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductByIdQuer request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new GeneralException<Product>("Product not found");

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.CategoryId
            );
    }
}