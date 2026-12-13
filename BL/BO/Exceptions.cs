
namespace BL.BO;
[Serializable]
public class BlIdNotFoundException : Exception
{

    public BlIdNotFoundException(string Message) : base(Message) { }
    public BlIdNotFoundException(string message, Exception innerException)
               : base(message, innerException) { }
}
[Serializable]
public class BlIdAlreadyExistException : Exception
{

    public BlIdAlreadyExistException(string Message) : base(Message) { }
    public BlIdAlreadyExistException(string message, Exception innerException)
               : base(message, innerException) { }
}
[Serializable]
public class BlWrongInputException : Exception
{
    public BlWrongInputException(string message) : base(message) { }
    public BlWrongInputException(string message, Exception inner) : base(message, inner) { }
}

