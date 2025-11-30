namespace hr.ecommerce.com.Common;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {

    }
}