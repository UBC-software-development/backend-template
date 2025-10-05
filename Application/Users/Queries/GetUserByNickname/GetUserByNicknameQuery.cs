using Application.Common.DTO.User;
using MediatR;

namespace Application.Users.Queries.GetUserByNickname;

public record GetUserByNicknameQuery(string Nickname) : IRequest<GetUserNicknameDto>;
