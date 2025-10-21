using Microsoft.AspNetCore.Mvc;
using reto9.Models;
using reto9.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/api/discount/check", ([FromBody] DiscountRequest request) =>
    {
        var discountService = new DiscountService();
        var result = discountService.CalculateDiscount(request);
        return Results.Ok(result);
    })
    .WithName("CheckDiscount")
    .WithOpenApi();

app.MapGet("/api/membership/status", () =>
    {
        return Results.Ok(new
        {
            membershipStatuses = new[] { "premium", "regular" }
        });
    })
    .WithName("GetMembershipStatuses")
    .WithOpenApi();

app.MapGet("/api/shoe/brands", () =>
    {
        return Results.Ok(new
        {
            brands = new[] { "Nike", "Adidas", "Reebok", "Puma", "New Balance" }
        });
    })
    .WithName("GetShoeBrands")
    .WithOpenApi();

app.MapGet("/api/shoe/seasons", () =>
    {
        return Results.Ok(new
        {
            seasons = new[] { "current", "past" }
        });
    })
    .WithName("GetShoeSeasons")
    .WithOpenApi();

app.Run();