using DataLayer.Data;
using Microsoft.EntityFrameworkCore;
using Services.Impl;
using Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);


// DB Context
builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ProductsDbConnection"),
        b => b.MigrationsAssembly("DataLayer")
    )
);

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();


app.MapControllers();
app.Run();
