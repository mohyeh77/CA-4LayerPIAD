#region Original
//using Application.Features.Products.Commands.CreateProduct;
//using Application.Features.Products.Queries.GetProductById;
//using Microsoft.AspNetCore.Mvc;

//namespace WebAPI.Controller;

//public class ProductsController: ApiControllerBase
//{
//    // إنشاء منتج جديد
//    [HttpPost]
//    public async Task<IActionResult> Create(CreateProductCommand cmd)
//    {
//        var result = await Sender.Send(cmd);
//        return Ok(result);
//    }
//    // جلب منتج بالمعرف ال ID
//    [HttpGet("{id}")]
//    public async Task<IActionResult> Get(Guid id)
//    {
//        var query = new GetProductByIdQuery(id);
//        var result = await Sender.Send(query);
//        return Ok(result);
//    }
//}

#endregion

using Application.Features.Products.Commands.CreateProduct;
using Application.Features.Products.Queries.GetProductById;
using Application.Features.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ISender sender) : ControllerBase
{
    // 1. إضافة منتج جديد
    // POST: api/products
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken ct)
    {
        // بنبعت الـ Command لـ MediatR والنتيجة هي الـ Guid بتاع المنتج الجديد
        var productId = await sender.Send(command, ct);

        // بنرجع 200 OK ومعاها المعرف
        return Ok(new { Id = productId });
    }

    // 2. جلب جميع المنتجات
    // GET: api/products
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? searchTerm, CancellationToken ct)
    {
        var query = new GetProductsQuery();
        var products = await sender.Send(query, ct);

        return Ok(products);
    }

    // 3. جلب منتج معين بواسطة المعرف
    // GET: api/products/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var query = new GetProductByIdQuery(id);
        var product = await sender.Send(query, ct);

        // لو الـ ProductNotFoundException اترمى، الميدلوير هو اللي هيهندله ويرجع 404
        return Ok(product);
    }
}