using CRUD.Customer.Domain.Abstractions;
using CRUD.Customer.Domain.Entities;
using Dapper;
using System.Data;

namespace CRUD.Customer.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        public CustomerRepository(IDbConnection connection, IDbTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public async Task<Domain.Entities.Customer> GetCustomerCodeAsync(int code)
        {
            const string sql = @"
                SELECT
                    code,doc_type_id,doc_number,given_names,first_surname,second_surname,gender_id,birth_date,email,is_active,created_at,updated_at
                FROM dbo.customers
                WHERE code = @Code And is_active = 1;

                SELECT
                    id,customer_code,phone_type,phone_number,is_active
                FROM dbo.customer_phones
                WHERE customer_code = @Code And is_active = 1
                ORDER BY id;

                SELECT
                    id,customer_code,address_type,address_line,is_active
                FROM dbo.customer_addresses
                WHERE customer_code = @Code And is_active = 1
                ORDER BY id;
                ";

            using var multi = await _connection.QueryMultipleAsync(
                sql,
                new { Code = code },
                transaction: _transaction
            );

            var customer = await multi.ReadSingleOrDefaultAsync<Domain.Entities.Customer>();
            if (customer == null)
                throw new KeyNotFoundException($"No se encontró el cliente con code {code}.");

            customer.Phones = (await multi.ReadAsync<Phone>()).AsList();
            customer.Addresses = (await multi.ReadAsync<Address>()).AsList();

            return customer;
        }
        public async Task<Domain.Entities.Customer> ExistsByDocumentAsync(int docTypeId, string docNumber)
        {
            const string sql = "SELECT is_active FROM customers WHERE doc_type_id = @DocTypeId AND doc_number = @DocNumber";
            var customer = await _connection.QueryFirstOrDefaultAsync<Domain.Entities.Customer>(
            sql, new { docTypeId, docNumber }, transaction: _transaction);

            return customer!;
        }

        public async Task<bool> GetByCodeAsync(int code)
        {
            const string sql = "SELECT COUNT(1) FROM customers WHERE code = @Code";
            return await _connection.ExecuteScalarAsync<int>(sql, new { Code = code }, transaction: _transaction) > 0;
        }

        public async Task<int> CreateAsync(Domain.Entities.Customer entity)
        {
            const string spName = "sp_InsertCustomer";

            var parameters = new
            {
                DocTypeId = entity.doc_type_id,
                DocNumber = entity.doc_number,
                GivenNames = entity.given_names,
                FirstSurname = entity.first_surname,
                SecondSurname = entity.second_surname,
                GenderId = entity.gender_id,
                BirthDate = entity.birth_date,
                Email = entity.email
            };

            var customerCode = await _connection.QuerySingleAsync<int>(
                spName,
                parameters,
                transaction: _transaction,
                commandType: CommandType.StoredProcedure
            );

            foreach (var phone in entity.Phones)
            {
                const string sqlPhone = @"INSERT INTO customer_phones (customer_code, phone_type, phone_number, is_active) 
                                            VALUES (@CustomerCode, @PhoneType, @PhoneNumber, 1)";
                var parametersPhone = new
                {
                    CustomerCode = customerCode,
                    PhoneType = phone.phone_type,
                    PhoneNumber = phone.phone_number
                };

                await _connection.ExecuteAsync(
                    sqlPhone, 
                    parametersPhone, 
                    transaction: _transaction
                );
            }

            foreach (var address in entity.Addresses)
            {
                const string sqlAddress = @"INSERT INTO customer_addresses (customer_code, address_type, address_line, is_active) 
                                            VALUES (@CustomerCode, @AddressType, @AddressLine, 1)";
                var parametersAddress = new
                {
                    CustomerCode = customerCode,
                    AddressType = address.address_type,
                    AddressLine = address.address_line
                };

                await _connection.ExecuteAsync(
                    sqlAddress,
                    parametersAddress,
                    transaction: _transaction
                );
            }

            return customerCode;
        }

        public async Task<bool> UpdateAsync(Domain.Entities.Customer customer)
        {
            const string sqlCustomer = @" UPDATE customers 
            SET doc_type_id = @doc_type_id, doc_number = @doc_number, birth_date = @birth_date,given_names = @given_names, 
                first_surname = @first_surname, second_surname = @second_surname, gender_id = @gender_id, email = @email,
                is_active = 1, updated_at = SYSDATETIME()
            WHERE code = @code";
            var rowsAffected = await _connection.ExecuteAsync(sqlCustomer, customer, transaction: _transaction);

            if (rowsAffected == 0) return false;

            var phoneIds = customer.Phones?.Where(p => p.id > 0).Select(p => p.id).ToList() ?? new List<int>();
            string sqlDeactivatePhones = phoneIds.Any()
                ? "UPDATE customer_phones SET is_active = 0 WHERE customer_code = @code AND id NOT IN @ids"
                : "UPDATE customer_phones SET is_active = 0 WHERE customer_code = @code";

            await _connection.ExecuteAsync(sqlDeactivatePhones, new { code = customer.code, ids = phoneIds }, transaction: _transaction);

            foreach (var phone in customer.Phones ?? new List<Phone>())
            {
                if (phone.id > 0)
                {
                    await _connection.ExecuteAsync(@"UPDATE customer_phones 
                    SET phone_number = @phone_number, phone_type = @phone_type 
                    WHERE id = @id", phone, transaction: _transaction);
                }
                else
                {
                    phone.customer_code = customer.code;
                    await _connection.ExecuteAsync(@"INSERT INTO customer_phones (customer_code, phone_type, phone_number, is_active) 
                    VALUES (@customer_code, @phone_type, @phone_number, 1)", phone, transaction: _transaction);
                }
            }

            var addressIds = customer.Addresses?.Where(a => a.id > 0).Select(a => a.id).ToList() ?? new List<int>();

            string sqlDeactivateAddress = addressIds.Any()
                ? "UPDATE customer_addresses SET is_active = 0 WHERE customer_code = @code AND id NOT IN @ids"
                : "UPDATE customer_addresses SET is_active = 0 WHERE customer_code = @code";

            await _connection.ExecuteAsync(sqlDeactivateAddress, new { code = customer.code, ids = addressIds }, transaction: _transaction);

            foreach (var addr in customer.Addresses ?? new List<Address>())
            {
                if (addr.id > 0)
                {
                    await _connection.ExecuteAsync(@"UPDATE customer_addresses 
                    SET address_line = @address_line, address_type = @address_type  
                    WHERE id = @id", addr, transaction: _transaction);
                }
                else
                {
                    addr.customer_code = customer.code;
                    await _connection.ExecuteAsync(@"INSERT INTO customer_addresses (customer_code, address_type, address_line, is_active) 
                    VALUES (@customer_code, @address_type, @address_line, 1)", addr, transaction: _transaction);
                }
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int code)
        {
            const string sqlPhones = "UPDATE customer_phones SET is_active = 0 WHERE customer_code = @Code";
            const string sqlAddresses = "UPDATE customer_addresses SET is_active = 0 WHERE customer_code = @Code";
            const string sqlCustomer = "UPDATE customers SET is_active = 0, updated_at = SYSDATETIME() WHERE code = @Code";

            await _connection.ExecuteAsync(sqlPhones, new { Code = code }, transaction: _transaction);
            await _connection.ExecuteAsync(sqlAddresses, new { Code = code }, transaction: _transaction);

            var rowsAffected = await _connection.ExecuteAsync(sqlCustomer, new { Code = code }, transaction: _transaction);

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<dynamic>> GetByBirthDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            const string sql = @"
            SELECT 
                FORMAT(birth_date,'dd/MM/yyyy') birth_date,
                LTRIM(RTRIM((given_names + ' ' + first_surname + ' ' + ISNULL(second_surname, '')))) AS full_name
            FROM customers 
            WHERE birth_date BETWEEN @StartDate AND @EndDate
              AND is_active = 1
            ORDER BY birth_date ASC";

            return await _connection.QueryAsync(sql, new { StartDate = startDate, EndDate = endDate }, transaction: _transaction);
        }

        public async Task<IEnumerable<dynamic>> GetByDocumentNumberAsync(string docNumber)
        {
            const string sql = @"
            SELECT 
                doc_number, 
                (given_names + ' ' + first_surname + ' ' + ISNULL(second_surname, '')) AS full_name
            FROM customers 
            WHERE doc_number LIKE @DocNumber
              AND is_active = 1
            ORDER BY doc_number DESC";

            return await _connection.QueryAsync(sql, new { DocNumber = $"%{docNumber}%" }, transaction: _transaction);
        }

        public async Task<IEnumerable<Domain.Entities.Customer>> GetByNameAsync(string searchTerm)
        {
            const string sql = @"
            SELECT * FROM customers 
            WHERE (given_names + ' ' + first_surname + ' ' + ISNULL(second_surname, '')) LIKE @Term
              AND is_active = 1
            ORDER BY given_names ASC, first_surname ASC";

            return await _connection.QueryAsync<Domain.Entities.Customer>(
                sql,
                new { Term = $"%{searchTerm}%" },
                transaction: _transaction
            );
        }

        public async Task<IEnumerable<dynamic>> GetWithMultipleAddressesAsync()
        {
            const string sql = @"
            WITH MultiAddressCustomers AS (
                SELECT customer_code
                FROM customer_addresses
                WHERE is_active = 1
                GROUP BY customer_code
                HAVING COUNT(id) > 1
            ),
            FirstAddresses AS (
                SELECT 
                    customer_code,
                    address_line,
                    ROW_NUMBER() OVER (PARTITION BY customer_code ORDER BY id ASC) as row_num
                FROM customer_addresses
                WHERE is_active = 1
                AND customer_code IN (SELECT customer_code FROM MultiAddressCustomers)
            )
            SELECT 
                fa.address_line as first_address,
                (c.given_names + ' ' + c.first_surname + ' ' + ISNULL(c.second_surname, '')) AS full_name
            FROM FirstAddresses fa
            INNER JOIN customers c ON fa.customer_code = c.code
            WHERE fa.row_num = 1 
              AND c.is_active = 1
            ORDER BY full_name ASC";

            return await _connection.QueryAsync(sql, transaction: _transaction);
        }

        public async Task<IEnumerable<dynamic>> GetWithMultiplePhonesAsync()
        {
            const string sql = @"
            SELECT 
                (c.given_names + ' ' + c.first_surname + ' ' + ISNULL(c.second_surname, '')) AS full_name,
                COUNT(p.id) AS total_phones
            FROM customers c
            INNER JOIN customer_phones p ON c.code = p.customer_code
            WHERE c.is_active = 1 
              AND p.is_active = 1
            GROUP BY c.code, c.given_names, c.first_surname, c.second_surname
            HAVING COUNT(p.id) > 1";

            return await _connection.QueryAsync(sql, transaction: _transaction);
        }
    }
}
