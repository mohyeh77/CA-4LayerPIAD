using Application;
using Infrastrucutre;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.Configure<SwaggerUIOptions>(options => 
    { options.ConfigObject.AdditionalItems["requestIntercepter"] = "function (req) {req.timeout=60000; return req;}"; });
builder.Services.AddOpenApi();
// 1. Add the following line to register the custom service : إضافة الطبقات بمعنى اصح حقنها 
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(); // لسهولة التجربة

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
