using Application.Common.DTO.User;
using Application.Users.Commands.CreateUser;
using Application.Users.Commands.UpdateUserNickname;
using Application.Users.Queries.GetUserByNickname;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs;
using WebApp.DTOs.User;

namespace WebApp.Controllers;

public class UserController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<ApiResponse<GetUserNicknameDto>> GetUserByNickname([FromQuery] string nickname)
    {
        var qry = new GetUserByNicknameQuery(nickname);
        return FormatResponse(await Mediator.Send(qry));
    }
    
    [HttpPost]
    public async Task CreateUser([FromBody] CreateUserDto dto)
    {
        var cmd = new CreateUserCommand(dto.Nickname);
        await Mediator.Send(cmd);
    }

    [HttpPut("{id:int}")]
    public async Task UpdateUserNickname([FromBody] UpdateUserNicknameDto dto, int id)
    {
        var cmd = new UpdateUserNicknameCommand(id, dto.Nickname);
        await Mediator.Send(cmd);
    }
}
