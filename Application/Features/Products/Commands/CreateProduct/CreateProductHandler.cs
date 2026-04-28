using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Aggregates.ProductAggregate;
using MediatR;

namespace Application.Features.Products.Commands.CreateProduct;

public class CreateProductHandler(IProductRepository repository) : IRequestHandler<CreateProductCommand, Guid> 
{
 
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken ct)
    {
        // هنا الـ request دي بتاعة إيه؟ 
        // request دي عبارة عن object من نوع CreateProductCommand اللي هو command اللي بيحتوي على البيانات المطلوبة لإنشاء المنتج الجديد زي الاسم والسعر ومعرف الفئة.
        // معنى كدهـ ان لازم الكونوستركتور يكون متوافق مع الـ request اللي هو CreateProductCommand.
        // صح ولا غلط？ 
        // صح， الكونوستركتور بتاع الـ Product لازم يكون متوافق مع البيانات اللي موجودة في الـ request اللي هو CreateProductCommand.
        var product = new Product(request.Name, request.Price, request.CategoryId);
        await repository.AddAsync(product, ct);
        return product.Id;
    }


}