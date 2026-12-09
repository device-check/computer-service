using shared_kernel.Exceptions.DomainLayerExceptions;

namespace domain.Exceptions
{    
    public class BusinessRuleViolationException : DomainLayerException
    {
        public BusinessRuleViolationException(string? message) : base(message)
        {
        }        
    }
}