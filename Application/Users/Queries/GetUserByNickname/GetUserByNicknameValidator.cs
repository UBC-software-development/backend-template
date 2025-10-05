using FluentValidation;

namespace Application.Users.Queries.GetUserByNickname;

public class GetUserByNicknameValidator : AbstractValidator<GetUserByNicknameQuery>
{
    public GetUserByNicknameValidator()
    {
        RuleFor(x => x.Nickname)
            .NotEmpty();
    }
}
