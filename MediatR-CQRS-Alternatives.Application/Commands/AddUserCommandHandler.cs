using Cortex.Mediator.Commands;
using MediatR_CQRS_Alternatives.Domain.Models;

namespace MediatR_CQRS_Alternatives.Application.Commands;

public class AddUserCommandHandler : ICommandHandler<AddUserCommand, User>
{
    public async Task<User> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {
        await Task.Delay(50, cancellationToken);
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.User.Name,
            Email = request.User.Email
        };
        
        return user;
    }
}
