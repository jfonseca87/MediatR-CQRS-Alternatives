using Cortex.Mediator.Commands;
using MediatR_CQRS_Alternatives.Domain.DTOs;
using MediatR_CQRS_Alternatives.Domain.Models;

namespace MediatR_CQRS_Alternatives.Application.Commands;

public record AddUserCommand(UserDto User) : ICommand<User>;
