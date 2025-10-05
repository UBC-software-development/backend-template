namespace Application.Common.DTO.User;

public class GetUserNicknameDto
{
    public int Identifier { get; set; }
    public string Nickname { get; set; } = string.Empty;
}
