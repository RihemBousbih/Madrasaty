namespace MadrasatyBackend.Application.Common.Exceptions;

public class AlreadyInDbException : Exception
{
    public AlreadyInDbException()
        : base()
    { }

    public AlreadyInDbException(string message)
        : base(message)
    { }

    public AlreadyInDbException(string message, Exception innerException)
        : base(message, innerException)
    { }

    public AlreadyInDbException(string name, object key)
        : base($"Entity \"{name}\" ({key}) is already in DB.")
    { }
}