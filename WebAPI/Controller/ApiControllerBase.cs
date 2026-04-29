using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controller;

[ApiController]
[Route("api/[controller]")]

public abstract class ApiControllerBase: ControllerBase
{
    private ISender _sender;
    // بتاعة إيه دي؟ 
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}
