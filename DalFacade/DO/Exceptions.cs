namespace DO;
[Serializable]
public class  DalIdNotFoundException : Exception
{

    public DalIdNotFoundException(string Message): base(Message)  {    }
    
}

[Serializable]
public class  DalIdAlreadyExistException : Exception
{
    public DalIdAlreadyExistException(string Message): base(Message){    }
    
}


