using CRUD.Customer.Application.DTOs.Customers;
using CRUD.Customer.Application.Validators;
using CRUD.Customer.Domain.Abstractions;
using CRUD.Customer.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
    /// <summary>
    /// Gestión de los clientes.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de clientes.
        /// </summary>
        /// <param name="unitOfWork">Unidad de trabajo para el acceso a datos.</param>
        public CustomersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Obtiene un cliente específico por su código único.
        /// </summary>
        /// <param name="code">Código interno del cliente.</param>
        /// <response code="200">Retorna el cliente encontrado con sus teléfonos y direcciones.</response>
        /// <response code="404">Si el cliente no existe o está inactivo.</response>
        [HttpGet("{code}")]
        public async Task<IActionResult> GetCustomerCode(int code)
        {
            if (code <= 0) return BadRequest("Código no válido.");

            try
            {
                var customer = await _unitOfWork.Customers.GetCustomerCodeAsync(code);
                return Ok(customer);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Crea un nuevo cliente en el sistema.
        /// </summary>
        /// <remarks>
        /// Realiza validaciones de edad, duplicidad de documento y reactivación si el usuario estaba inactivo.
        /// </remarks>
        /// <param name="dto">Datos del cliente, incluyendo listas de teléfonos y direcciones.</param>
        /// <response code="201">Cliente creado exitosamente.</response>
        /// <response code="400">Si los datos son inválidos o el documento ya está activo.</response>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            if (dto == null) return BadRequest("Datos no válidos");

            var validator = new CustomerCreateDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var allDocTypes = await _unitOfWork.DocumentTypes.GetAllAsync();
            var allGenders = await _unitOfWork.Genders.GetAllAsync();

            var entity = new Customer.Domain.Entities.Customer
            {
                doc_type_id = allDocTypes.First(t => t.code.ToUpper() == dto.doc_type.ToUpper()).id,
                doc_number = dto.doc_number,
                given_names = dto.given_names,
                first_surname = dto.first_surname,
                second_surname = dto.second_surname,
                gender_id = allGenders.First(g => g.code.ToUpper() == dto.gender.ToUpper()).id,
                birth_date = dto.birth_date,
                email = dto.email,
                Phones = dto.phones.Select(p => new Phone { phone_type = p.phone_type, phone_number = long.Parse(p.phone_number) }).ToList(),
                Addresses = dto.addresses.Select(a => new Address { address_type = a.address_type, address_line = a.address_line }).ToList()
            };

            try
            {
                var existsCustomer = await _unitOfWork.Customers.ExistsByDocumentAsync(entity.doc_type_id, entity.doc_number);
                if (existsCustomer != null)
                {
                    if (existsCustomer.is_active)
                    {
                        return BadRequest("El tipo y número de documento ya existe en el sistema.");
                    }
                    else
                    {
                        return BadRequest("El usuario ya esta creado en el sistema pero se encuentra inactivo.");
                    }
                }

                var newCode = await _unitOfWork.Customers.CreateAsync(entity);
                var created = await _unitOfWork.Customers.GetCustomerCodeAsync(newCode);
                await _unitOfWork.CompleteAsync();
                var response = new CustomerResponseDto
                {
                    code = created.code,
                    doc_type = allDocTypes.First(t => t.id == created.doc_type_id).code,
                    doc_number = created.doc_number,
                    given_names = created.given_names,
                    first_surname = created.first_surname,
                    second_surname = created.second_surname,
                    gender = allGenders.First(g => g.id == created.gender_id).code,
                    birth_date = created.birth_date.ToString("dd/MM/yyyy"),
                    email = created.email,
                    is_active = created.is_active,
                    Phones = created.Phones.Select(p => new PhoneResponseDto
                    {
                        id = p.id,
                        customer_code = p.customer_code,
                        phone_type = p.phone_type,
                        phone_number = p.phone_number,
                        is_active = p.is_active
                    }).ToList(),
                    Addresses = created.Addresses.Select(a => new AddressResponseDto
                    {
                        id = a.id,
                        customer_code = a.customer_code,
                        address_type = a.address_type,
                        address_line = a.address_line,
                        is_active = a.is_active
                    }).ToList(),
                    created_at = created.created_at,
                    updated_at = created.updated_at
                };
                return CreatedAtAction(nameof(GetCustomerCode), new { code = newCode }, response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Busca clientes por coincidencia en su nombre completo.
        /// </summary>
        /// <param name="name">Nombre o parte del nombre a buscar.</param>
        /// <response code="200">Lista de clientes que coinciden con la búsqueda (Orden A-Z).</response>
        [HttpGet("searchName")]
        public async Task<IActionResult> SearchName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("El término de búsqueda no puede estar vacío.");
            }

            var customers = await _unitOfWork.Customers.GetByNameAsync(name);

            if (customers == null || !customers.Any())
            {
                return NotFound($"No se encontraron clientes que coincidan con '{name}'.");
            }

            var allDocTypes = await _unitOfWork.DocumentTypes.GetAllAsync();
            var allGenders = await _unitOfWork.Genders.GetAllAsync();
            var response = new List<CustomerResponseDto>();

            foreach (var customer in customers) {
                var created = await _unitOfWork.Customers.GetCustomerCodeAsync(customer.code);
                response.Add(new CustomerResponseDto
                {
                    code = created.code,
                    doc_type = allDocTypes.First(t => t.id == created.doc_type_id).code,
                    doc_number = created.doc_number,
                    given_names = created.given_names,
                    first_surname = created.first_surname,
                    second_surname = created.second_surname,
                    gender = allGenders.First(g => g.id == created.gender_id).code,
                    birth_date = created.birth_date.ToString("dd/MM/yyyy"),
                    email = created.email,
                    is_active = created.is_active,
                    Phones = created.Phones.Select(p => new PhoneResponseDto
                    {
                        id = p.id,
                        customer_code = p.customer_code,
                        phone_type = p.phone_type,
                        phone_number = p.phone_number,
                        is_active = p.is_active
                    }).ToList(),
                    Addresses = created.Addresses.Select(a => new AddressResponseDto
                    {
                        id = a.id,
                        customer_code = a.customer_code,
                        address_type = a.address_type,
                        address_line = a.address_line,
                        is_active = a.is_active
                    }).ToList(),
                    created_at = created.created_at,
                    updated_at = created.updated_at
                });
            }

            return Ok(response);
        }

        /// <summary>
        /// Busca clientes por número de documento.
        /// </summary>
        /// <param name="document">Número de documento (parcial o exacto).</param>
        /// <response code="200">Lista de clientes ordenada de mayor a menor número de documento.</response>
        [HttpGet("search-by-document")]
        public async Task<IActionResult> GetByDocument([FromQuery] string document)
        {
            if (string.IsNullOrWhiteSpace(document))
            {
                return BadRequest("El número de documento es requerido para la búsqueda.");
            }

            var results = await _unitOfWork.Customers.GetByDocumentNumberAsync(document);

            if (results == null || !results.Any())
            {
                return NotFound("No se encontraron clientes con ese número de documento.");
            }

            return Ok(results);
        }

        /// <summary>
        /// Consulta clientes nacidos en un rango de fechas específico.
        /// </summary>
        /// <param name="start">Fecha inicial del rango.</param>
        /// <param name="end">Fecha final del rango.</param>
        /// <response code="200">Clientes ordenados de la fecha más antigua a la más reciente.</response>
        [HttpGet("search-by-birthday")]
        public async Task<IActionResult> GetByBirthdayRange([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            if (start > end)
            {
                return BadRequest("La fecha inicial no puede ser mayor a la fecha final.");
            }

            var results = await _unitOfWork.Customers.GetByBirthDateRangeAsync(start, end);

            if (results == null || !results.Any())
            {
                return NotFound("No se encontraron clientes en ese rango de fechas.");
            }

            return Ok(results);
        }

        /// <summary>
        /// Reporte de clientes que poseen más de un número telefónico activo.
        /// </summary>
        [HttpGet("reports/multiple-phones")]
        public async Task<IActionResult> GetMultiplePhonesReport()
        {
            var report = await _unitOfWork.Customers.GetWithMultiplePhonesAsync();

            if (report == null || !report.Any())
            {
                return Ok(new List<object>());
            }

            return Ok(report);
        }

        /// <summary>
        /// Reporte de clientes con más de una dirección. Retorna solo la primera dirección registrada.
        /// </summary>
        [HttpGet("reports/multiple-addresses")]
        public async Task<IActionResult> GetCustomersWithMultipleAddresses()
        {
            var results = await _unitOfWork.Customers.GetWithMultipleAddressesAsync();

            if (results == null || !results.Any())
            {
                return Ok(new { message = "No se encontraron clientes con más de una dirección activa.", data = new List<object>() });
            }

            return Ok(results);
        }

        /// <summary>
        /// Actualiza la información completa de un cliente existente.
        /// </summary>
        /// <param name="code">Código del cliente a actualizar.</param>
        /// <param name="dto">Nuevos datos del cliente.</param>
        /// <response code="200">Actualización exitosa (incluye sincronización de teléfonos y direcciones).</response>
        [HttpPut("{code}")]
        public async Task<IActionResult> Update(int code, [FromBody] CustomerUpdateDto dto)
        {
            var existingCustomer = await _unitOfWork.Customers.GetByCodeAsync(code);
            if (!existingCustomer)
            {
                return NotFound($"No se encontró ningún cliente con el código {code}.");
            }

            var validator = new CustomerUpdateDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var allDocTypes = await _unitOfWork.DocumentTypes.GetAllAsync();
            var allGenders = await _unitOfWork.Genders.GetAllAsync();

            var entity = new Customer.Domain.Entities.Customer
            {
                code = code,
                doc_type_id = allDocTypes.First(t => t.code.ToUpper() == dto.doc_type.ToUpper()).id,
                doc_number = dto.doc_number,
                given_names = dto.given_names,
                first_surname = dto.first_surname,
                second_surname = dto.second_surname,
                gender_id = allGenders.First(g => g.code.ToUpper() == dto.gender.ToUpper()).id,
                birth_date = dto.birth_date,
                email = dto.email,
                Phones = dto.Phones.Select(p => new Phone { id = p.id, phone_type = p.phone_type, phone_number = long.Parse(p.phone_number) }).ToList(),
                Addresses = dto.Addresses.Select(a => new Address { id = a.id, address_type = a.address_type, address_line = a.address_line }).ToList()
            };

            try
            {
                await _unitOfWork.Customers.UpdateAsync(entity);

                await _unitOfWork.CompleteAsync();

                return Ok("Cliente y sus datos relacionados actualizados correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno al actualizar los datos: {ex.Message}");
            }
        }

        /// <summary>
        /// Realiza un borrado lógico (desactivación) del cliente y sus datos relacionados.
        /// </summary>
        /// <param name="code">Código del cliente a desactivar.</param>
        /// <response code="200">El cliente y toda su información relacionada han sido desactivados exitosamente.</response>
        /// <response code="404">Si el cliente no existe o ya ha sido inactivado.</response>
        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(int code)
        {
            bool deleted = await _unitOfWork.Customers.DeleteAsync(code);

            if (!deleted) return NotFound("El cliente no existe o ya ha sido inactivado.");

            await _unitOfWork.CompleteAsync();

            return Ok("El cliente y toda su información relacionada han sido desactivados exitosamente.");
        }
    }
}
