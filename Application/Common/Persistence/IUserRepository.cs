using Domain.Entities;

namespace Application.Common.Persistence;

public interface IUserRepository : IRepository<User>
{
    public Task<User?> GetByNickname(string nickname);
}
