using Application.Common.Persistence;
using MediatR;

namespace Application.Users.Commands.UpdateUserNickname;

public class UpdateUserNicknameHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserNicknameCommand>
{
    private readonly IUserRepository _userRepository = unitOfWork.GetRepository<IUserRepository>();
    
    public async Task Handle(UpdateUserNicknameCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetById(request.Id);
        if (user == null)
        {
            throw new NullReferenceException("User not found");
        }
        
        user.Nickname = request.Nickname;
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
