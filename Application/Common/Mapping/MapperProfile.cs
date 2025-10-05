using Application.Common.DTO.User;
using Domain.Entities;

namespace Application.Common.Mapping;

public class MapperProfile : AutoMapper.Profile
{
    public MapperProfile()
    {
        CreateMap<User, GetUserNicknameDto>()
            .ForMember(dto => dto.Identifier, opt =>
                opt.MapFrom(x => x.Id));
    }
}
