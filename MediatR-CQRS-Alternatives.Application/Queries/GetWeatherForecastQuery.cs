using Cortex.Mediator.Queries;
using MediatR_CQRS_Alternatives.Domain.Models;

namespace MediatR_CQRS_Alternatives.Application.Queries;

public class GetWeatherForecastQuery : IQuery<IEnumerable<WeatherForecast>>;
