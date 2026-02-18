namespace CRUD.Customer.Domain.Abstractions
{
    public interface IUnitOfWork: IDisposable
    {
        ICustomerRepository Customers {  get; }
        IDocumentTypeRepository DocumentTypes { get; }
        IGenderRepository Genders { get; }
        Task<int> CompleteAsync();
    }
}
