using MediatR;

namespace Application.Features.Products.Commands.CreateProduct;

// نستخدم record لضمان عدم تغيير البيانات (Immutability) ولتبسيط الكود
// الرد المتوقع هنا هو Guid (المُعرف الخاص بالمنتج الجديد)
public record CreateProductCommand(string name, decimal price, int categoryId, string description, int stockQuantity) : IRequest<int>;
#region working but?
//using Application.Abstractions;
//using Domain.Aggregates.ProductAggregate;
//using MediatR;

//namespace Application.Features.Products.Commands.CreateProduct;

//public record CreateProductCommand(
//    string Name,
//    decimal Price,
//    string Description,
//    int CategoryId,
//    int stockQuantity
//    ) : IRequest<int>;

//public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, int>
//{
//    private readonly IProductRepository _productRepository;
//    private readonly IAppDbContext _appDbContext;

//    public CreateProductCommandHandler(IProductRepository productRepository, IAppDbContext _context)
//    {
//        _productRepository = productRepository;
//        _appDbContext = _context;
//    }
//    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
//    {
//        // is the parameter order important in this step
//        var product = new Product(request.Name,  request.Description, request.Price, request.CategoryId, request.stockQuantity);
//        await _productRepository.AddAsync(product, ct);
//        // check if _appDbContext not null
//        if(_appDbContext is not null)
//            await _appDbContext.SaveChangesAsync(ct); // خلاص اشتغلت بص مش بيحفظ على الداتا بيز

//        return product.Id;
//    }
//}

#endregion