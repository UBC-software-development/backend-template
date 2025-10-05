using MediatR;

namespace Application.Users.Commands.CreateUser;

public record CreateUserCommand(string Nickname) : IRequest;
