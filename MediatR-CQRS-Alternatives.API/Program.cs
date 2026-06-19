using Cortex.Mediator;
using MediatR_CQRS_Alternatives.Application;
using MediatR_CQRS_Alternatives.Application.Commands;
using MediatR_CQRS_Alternatives.Application.Queries;
using MediatR_CQRS_Alternatives.Domain.DTOs;
using MediatR_CQRS_Alternatives.Domain.Models;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI( options => 
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.RoutePrefix = string.Empty;
    });
}

app.MapGet("/weatherforecast", async ([FromServices] IMediator mediator) =>
{
    var result = await mediator.SendQueryAsync<GetWeatherForecastQuery, IEnumerable<WeatherForecast>>(new GetWeatherForecastQuery());
    return Results.Ok(result);
})
.WithName("GetWeatherForecast");

app.MapPost("/user", async ([FromServices] IMediator mediator, [FromBody] UserDto user) =>
{
    var result = await mediator.SendCommandAsync<AddUserCommand, User>(new AddUserCommand(user));
    return Results.Ok(result);
})
.WithName("CreateUser");

app.Run();
