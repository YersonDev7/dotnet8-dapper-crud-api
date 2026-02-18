namespace CRUD.Customer.Domain.Abstractions
{
    public interface ICustomerRepository
    {
        Task<Entities.Customer> ExistsByDocumentAsync(int docTypeId, string docNumber);
        Task<bool> GetByCodeAsync(int code);
        Task<Entities.Customer> GetCustomerCodeAsync(int code);
        Task<int> CreateAsync(Entities.Customer customer);
        Task<bool> UpdateAsync(Entities.Customer customer);
        Task<bool> DeleteAsync(int code);
        Task<IEnumerable<Entities.Customer>> GetByNameAsync(string searchTerm);
        Task<IEnumerable<dynamic>> GetByDocumentNumberAsync(string docNumber);
        Task<IEnumerable<dynamic>> GetByBirthDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<dynamic>> GetWithMultiplePhonesAsync();
        Task<IEnumerable<dynamic>> GetWithMultipleAddressesAsync();
    }
}
