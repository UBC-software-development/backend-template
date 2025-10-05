using Application.Common.DTO.User;
using Application.Common.Exceptions;
using Application.Common.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Users.Queries.GetUserByNickname;

public class GetUserByNicknameHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<GetUserByNicknameQuery, GetUserNicknameDto>
{
    private readonly IUserRepository _userRepository = unitOfWork.GetRepository<IUserRepository>();

    public async Task<GetUserNicknameDto> Handle(GetUserByNicknameQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByNickname(request.Nickname);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        
        return mapper.Map<GetUserNicknameDto>(user);
    }
}
