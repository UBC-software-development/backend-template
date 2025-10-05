using MediatR;

namespace Application.Users.Commands.UpdateUserNickname;

public record UpdateUserNicknameCommand(int Id, string Nickname) : IRequest;
