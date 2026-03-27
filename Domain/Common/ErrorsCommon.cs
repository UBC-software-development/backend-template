namespace Domain.Common;

public static class ErrorsCommon
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NotFound = new("ErrorsCommon.NotFound", "Entity was not found");
    public static readonly Error NullValue = new("ErrorsCommon.NullValue", "Value is null");
}