using FluentValidation;

namespace Application.Users.Commands.UpdateUserNickname;

public class UpdateUserNicknameValidator :  AbstractValidator<UpdateUserNicknameCommand>
{
    public UpdateUserNicknameValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
        
        RuleFor(x => x.Nickname)
            .NotEmpty();
    }
}
