using DataLayer.Data;
using Microsoft.EntityFrameworkCore;
using Services.Impl;
using Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

AppDomain.CurrentDomain.FirstChanceException += (sender, eventArgs) =>
{
    Console.WriteLine(eventArgs.Exception.ToString());
};


// DB
builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ProductsDbConnection"),
        b => b.MigrationsAssembly("DataLayer")
    )
);

// Services
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
