namespace Domain.Common;

public class Result<TValue> : Result
{
    private readonly TValue? _value;
    
    protected internal Result(TValue?  value, bool isSuccess, Error error) : base(isSuccess, error)
    {
        _value = value;
    }
    
    public TValue Value => IsSuccess ? _value! : throw new InvalidOperationException("The failure of the result cannot be accessed");

    public static implicit operator Result<TValue>(TValue? value) => value is null 
            ? new(default, false, ErrorsCommon.NullValue) 
            : new(value, true, ErrorsCommon.None);
    
    public static implicit operator Result<TValue>(Error error) => new(default, false, error);
}