using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Aggregates.ProductAggregate;
using Domain.Common;
using MediatR;

namespace Application.Features.Products.Commands.CreateProduct;

public class CreateProductHandler(IProductRepository repository) : IRequestHandler<CreateProductCommand, int>
{
    //private readonly IProductRepository _repository; خلاص دي معمولة في الكود من الأول
    private readonly IAppDbContext _appDbContext;
 
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        // هنا الـ request دي بتاعة إيه؟ 
        // request دي عبارة عن object من نوع CreateProductCommand اللي هو command اللي بيحتوي على البيانات المطلوبة لإنشاء المنتج الجديد زي الاسم والسعر ومعرف الفئة.
        // معنى كدهـ ان لازم الكونوستركتور يكون متوافق مع الـ request اللي هو CreateProductCommand.
        // صح ولا غلط？ 
        // صح， الكونوستركتور بتاع الـ Product لازم يكون متوافق مع البيانات اللي موجودة في الـ request اللي هو CreateProductCommand.
        var product = new Product(request.Name, request.Description, request.Price, request.CategoryId, request.stockQuantity);

        await repository.AddAsync(product, ct);
        await _appDbContext.SaveChangesAsync(ct);
        return product.Id;
    }

    //public Task<int> SaveChangesAsync(CancellationToken ct = default)
    //{
    //    throw new NotImplementedException();
    //}
}