using Application.Common.Persistence;
using Domain.Entities;
using MediatR;

namespace Application.Users.Commands.CreateUser;

public class CreateUserHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateUserCommand>
{
    private readonly IUserRepository _userRepository = unitOfWork.GetRepository<IUserRepository>();
    public async Task Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            Nickname = request.Nickname,
        };

        await _userRepository.Insert(user);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
