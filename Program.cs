using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicketPriceEngine.Services;
using TicketPriceEngine.Rules;

var builder = WebApplication.CreateBuilder(args);

// Add controllers (we'll use controllers for the pricing endpoints)
builder.Services.AddControllers();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<PricingService>();

// order of registration is the order PricingService will receive them
builder.Services.AddSingleton<IPriceRule, SeatClassRule>();
builder.Services.AddSingleton<IPriceRule, FullnessRule>();
builder.Services.AddSingleton<IPriceRule, TimeToEventRule>();
builder.Services.AddSingleton<IPriceRule, PromoRule>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Optional: enable HTTPS redirection in dev if you have HTTPS configured
// app.UseHttpsRedirection();

app.UseAuthorization();

// Map controllers (important!)
app.MapControllers();

// Root endpoint so visiting "/" doesn't 404
app.MapGet("/", () => Results.Text("Ticket Price Engine API is running. Try /api/prices or /swagger"));

app.Run();
