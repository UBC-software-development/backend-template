namespace Domain.Common;

public class Error : Exception
{
    public string Code { get; }
    public override string Message { get; }
    
    public Error(string code, string message) 
    {
        Message = message;
        Code = code;
    }
    
    public static implicit operator string(Error error) => error.Code;

    public static bool operator ==(Error? first, Error? second)
    {
        if(first is null && second is null)
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }
        
        return first.Equals(second);
    }

    public static bool operator !=(Error? first, Error? second)
    {
        return !(first == second);    
    }
    
    public override bool Equals(object? obj)
    {
        if(obj is not Error error) return false;
        return error.Code == Code && error.Message == Message;
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(Code, Message);
    }
}