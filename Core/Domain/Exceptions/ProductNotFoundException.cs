namespace Domain.Exceptions
{
    public class ProductNotFoundException : NotFoundException
    {
        public ProductNotFoundException(int id)
           : base($"Product with ID {id} was not found.") 
        { }
    }
}
