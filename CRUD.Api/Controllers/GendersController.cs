using CRUD.Customer.Application.DTOs.Genders;
using CRUD.Customer.Domain.Abstractions;
using CRUD.Customer.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
    /// <summary>
    /// Gestión de los géneros para la caracterización de clientes.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class GendersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de clientes.
        /// </summary>
        /// <param name="unitOfWork">Unidad de trabajo para el acceso a datos.</param>
        public GendersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Obtiene el catálogo completo de géneros.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var genders = await _unitOfWork.Genders.GetAllAsync();
            return Ok(genders);
        }

        /// <summary>
        /// Crea una nueva opción de género.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GenderCreateDto dto)
        {
            if (dto == null) return BadRequest("Datos no válidos");

            var entity = new Gender
            {
                code = dto.code,
                name = dto.name
            };

            try
            {
                int newId = await _unitOfWork.Genders.CreateAsync(entity);
                await _unitOfWork.CompleteAsync();
                var response = new GenderResponseDto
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
        /// Modifica un género existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] GenderUpdateDto dto)
        {
            if (dto == null) return BadRequest("Datos no validos");

            var entity = new Gender
            {
                id = id,
                code = dto.code,
                name = dto.name,
                is_active = dto.is_active
            };

            try
            {
                bool updated = await _unitOfWork.Genders.UpdateAsync(entity);
                await _unitOfWork.CompleteAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Elimina (lógicamente) un género del catálogo.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool deleted = await _unitOfWork.Genders.DeleteAsync(id);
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
