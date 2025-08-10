
namespace TaxManagement.Exceptions
{
    public class TaxNotFoundException : Exception
    {
        public TaxNotFoundException() { }

        public TaxNotFoundException(string message) 
            : base(message) { }

        public TaxNotFoundException(string message, Exception innerException) 
            : base(message, innerException) { }
    }
}
