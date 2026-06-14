
//dotnet new web -n MyWebApp && cd MyWebApp && dotnet run
//dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL && dotnet add package Microsoft.EntityFrameworkCore.Tools
// dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
// dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
// dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0


//dotnet clean
//dotnet build

//dotnet ef migrations add InitialCreate
//dotnet ef database update

// dotnet ef migrations add SecondCreate
// dotnet ef database update

using Microsoft.EntityFrameworkCore;
using Shop_P41.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShopContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddControllersWithViews();
var app = builder.Build();

app.UseRouting();
app.UseStaticFiles();
app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Product}/{action=Index}/{id?}");
 

app.Run();
