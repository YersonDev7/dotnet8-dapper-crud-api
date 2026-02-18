using CRUD.Customer.Domain.Entities;

namespace CRUD.Customer.Domain.Abstractions
{
    public interface IDocumentTypeRepository
    {
        Task<IEnumerable<DocumentType>> GetAllAsync();
        Task<int> CreateAsync(DocumentType documentType);
        Task<bool> UdpateAsync(DocumentType documentType);
        Task<bool> DeleteAsync(int id);
    }
}
