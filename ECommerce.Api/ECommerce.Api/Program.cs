using ECommerce.Api.Repositories;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var imageRoot = builder.Configuration["ImageStorage:RootPath"];
if (string.IsNullOrWhiteSpace(imageRoot))
{
    throw new InvalidOperationException("系統未找到靜態圖片的存儲路徑。");
}

builder.Services.AddControllers();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CategoryRepository>();


var app = builder.Build();


app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(imageRoot),
        RequestPath = "/api/category/download"
    }
);
app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(imageRoot),
        RequestPath = "/api/product/download"
    }
);
app.MapControllers();


app.Run();