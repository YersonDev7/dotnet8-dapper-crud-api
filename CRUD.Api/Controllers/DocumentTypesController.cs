using CRUD.Customer.Application.DTOs.DocumentTypes;
using CRUD.Customer.Domain.Abstractions;
using CRUD.Customer.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
    /// <summary>
    /// Gestión de los tipos de documentos permitidos (Cédula, Pasaporte, etc).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTypesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de clientes.
        /// </summary>
        /// <param name="unitOfWork">Unidad de trabajo para el acceso a datos.</param>
        public DocumentTypesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Obtiene todos los tipos de documento activos.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var docTypes = await _unitOfWork.DocumentTypes.GetAllAsync();
            return Ok(docTypes);
        }

        /// <summary>
        /// Registra un nuevo tipo de documento.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentTypeCreateDto dto)
        {
            if (dto == null) return BadRequest("Datos no válidos.");

            var entity = new DocumentType
            {
                code = dto.code,
                name = dto.name
            };

            try
            {
                int newId = await _unitOfWork.DocumentTypes.CreateAsync(entity);
                await _unitOfWork.CompleteAsync();
                var response = new DocumentTypeResponseDto
                {
                    id = newId,
                    code = entity.code,
                    name = entity.name,
                    is_active = entity.is_active
                };
                return CreatedAtAction(nameof(GetAll), new { id = newId }, response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza un tipo de documento existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DocumentTypeUpdateDto dto)
        {
            if (dto == null) return BadRequest("Datos no válidos.");

            var entity = new DocumentType
            {
                id = id,
                code = dto.code,
                name = dto.name,
                is_active = dto.is_active
            };

            try
            {
                bool updated = await _unitOfWork.DocumentTypes.UdpateAsync(entity);
                await _unitOfWork.CompleteAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Desactiva un tipo de documento.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool deleted = await _unitOfWork.DocumentTypes.DeleteAsync(id);
                if (!deleted)
                {
                    return NotFound(new { message = "El registro no existe o ya está inactivo." });
                }
                await _unitOfWork.CompleteAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
