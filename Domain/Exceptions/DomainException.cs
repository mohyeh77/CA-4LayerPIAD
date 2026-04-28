namespace Domain.Exceptions
{
     public abstract class DomainException: Exception
    {
        protected DomainException(string message): base(message)
        {
            // what if we do something here?
        }
        protected DomainException(string message, Exception innerException): base(message, innerException)
        {
        }
    }
}
