using CRUD.Customer.Domain.Abstractions;
using CRUD.Customer.Domain.Entities;
using Dapper;
using System.Data;

namespace CRUD.Customer.Infrastructure.Repositories
{
    public class DocumentTypeRepository : IDocumentTypeRepository
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        public DocumentTypeRepository(IDbConnection connection, IDbTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public async Task<IEnumerable<DocumentType>> GetAllAsync()
        {
            const string sql = "SELECT id, code, name, is_active FROM document_types WHERE is_active = 1";
            return await _connection.QueryAsync<DocumentType>(sql, transaction: _transaction);
        }

        public async Task<int> CreateAsync(DocumentType entity)
        {
            const string spName = "sp_InsertDocumentType";

            var parameters = new
            {
                Code = entity.code,
                Name = entity.name
            };

            return await _connection.QuerySingleAsync<int>(
                spName,
                parameters,
                transaction: _transaction,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> UdpateAsync(DocumentType entity)
        {
            const string spName = "sp_UpdateDocumentType";
            var parameters = new
            {
                Id = entity.id,
                Code = entity.code,
                Name = entity.name,
                IsActive = entity.is_active
            };

            var rows = await _connection.ExecuteAsync(
                spName,
                parameters,
                transaction: _transaction,
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "UPDATE document_types SET is_active = 0 Where id = @Id And is_active = 1";
            var rows = await _connection.ExecuteAsync( 
                sql, 
                new { Id = id},
                transaction: _transaction 
            );

            return rows > 0;
        }
    }
}
