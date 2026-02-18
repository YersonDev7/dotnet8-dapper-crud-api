using CRUD.Customer.Domain.Entities;

namespace CRUD.Customer.Domain.Abstractions
{
    public interface IGenderRepository
    {
        Task<IEnumerable<Gender>> GetAllAsync();
        Task<int> CreateAsync(Gender gender);
        Task<bool> UpdateAsync(Gender gender);
        Task<bool> DeleteAsync(int id);
    }
}
