using Application.Common.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class UserRepository(DbContext ctx) : BaseRepository<User>(ctx), IUserRepository
{
    public Task<User?> GetByNickname(string nickname)
    {
        return Entities.FirstOrDefaultAsync(u => u.Nickname == nickname);
    }
}
