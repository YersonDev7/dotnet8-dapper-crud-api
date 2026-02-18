using CRUD.Customer.Domain.Abstractions;
using CRUD.Shared.Data;
using System.Data;

namespace CRUD.Customer.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection _connection;
        private IDbTransaction _transaction;

        public ICustomerRepository Customers { get; }
        public IDocumentTypeRepository DocumentTypes { get; }
        public IGenderRepository Genders { get; }

        public UnitOfWork(DbConnectionFactory dbConnectionFactory)
        {
            _connection = dbConnectionFactory.CreateConnection();
            _connection.Open();
            _transaction = _connection.BeginTransaction();

            Customers = new CustomerRepository(_connection, _transaction);
            DocumentTypes = new DocumentTypeRepository(_connection, _transaction);
            Genders = new GenderRepository(_connection, _transaction);
        }

        public async Task<int> CompleteAsync()
        {
            try
            {
                _transaction.Commit();
                return await Task.FromResult(1);
            }
            catch (Exception)
            {
                _transaction.Rollback();
                throw;
            }
            finally
            {
                _transaction.Dispose();
                _transaction = _connection.BeginTransaction();
            }
        }

        public void Dispose() { 
            _transaction?.Dispose();
            _connection.Close();
            _connection.Dispose();
        }
    }
}
