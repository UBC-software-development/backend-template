namespace Domain.Common;

public class Result
{
    public Error Error { get; }
    
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != ErrorsCommon.None)
        {
            throw new ArgumentException("Success result cannot contain any errors");
        }

        if (!isSuccess && error == ErrorsCommon.None)
        {
            throw new ArgumentException("Failure result must contain any errors");
        }
        
        IsSuccess = isSuccess;
        Error = error;
    }
    
    public static implicit operator Result(Error error) => new (false, error);

    public static Result Success() => new(true, ErrorsCommon.None);
    public static Result Failure(Error error) => new(false, error);
}