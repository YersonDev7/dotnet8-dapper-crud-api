using CRUD.Customer.Application.DTOs.Customers;
using CRUD.Customer.Domain.Abstractions;
using FluentValidation;

namespace CRUD.Customer.Application.Validators
{
    public class CustomerUpdateDtoValidator : AbstractValidator<CustomerUpdateDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerUpdateDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.doc_type).NotEmpty().WithMessage("El tipo de documento es obligatorio.")
                .MustAsync(async (type, cancellation) =>
                {
                    var types = await _unitOfWork.DocumentTypes.GetAllAsync();
                    return types.Any(t => t.code.ToUpper() == type.ToUpper());
                })
                .WithMessage("El tipo de documento no es válido o no existe.");

            RuleFor(x => x.doc_number)
                .NotEmpty().WithMessage("El documento es obligatorio.")
                .Matches(@"^[0-9]{1,11}$").WithMessage("El documento debe ser numérico y máximo 11 dígitos.");

            RuleFor(x => x.given_names)
                .NotEmpty().WithMessage("Los nombres son obligatorios.")
                .MaximumLength(30).WithMessage("La longitud máxima es de 30 caracteres.");

            RuleFor(x => x.first_surname)
                .NotEmpty().WithMessage("El primer apellido es obligatorio")
                .MaximumLength(30).WithMessage("La longitud máxima es de 30 caracteres.");

            RuleFor(x => x.second_surname).MaximumLength(30).WithMessage("La longitud máxima es de 30 caracteres para el segundo apellido.");

            RuleFor(x => x.gender).NotEmpty().WithMessage("El género es obligatorio.")
                .MustAsync(async (g, cancellation) =>
                {
                    var genders = await _unitOfWork.Genders.GetAllAsync();
                    return genders.Any(gen => gen.code.ToUpper() == g.ToUpper());
                })
                .WithMessage("El género no es válido.");

            RuleFor(x => x.birth_date).NotEmpty().WithMessage("La fecha de nacimiento es obligatoria");

            RuleFor(x => x.Phones).NotEmpty().WithMessage("Debe ingresar al menos un teléfono.");

            RuleFor(x => x.Addresses).NotEmpty().WithMessage("Debe ingresar al menos una dirección.");

            RuleFor(x => x.email).Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$").WithMessage("El formato del email no es válido.");

            RuleForEach(x => x.Phones).ChildRules(phone => {
                phone.RuleFor(p => p.phone_number)
                    .Matches(@"^[0-9]+$").WithMessage("El teléfono debe contener solo números.")
                    .MaximumLength(15).WithMessage("El teléfono es demasiado largo.");
            });

            RuleFor(x => x).Custom((dto, context) => {
                int age = DateTime.Today.Year - dto.birth_date.Year;
                if (dto.birth_date.Date > DateTime.Today.AddYears(-age)) age--;

                if (age <= 7 && dto.doc_type != "RC")
                    context.AddFailure("doc_type", "Solo se permite Registro Civil (RC) para menores de 7 años.");
                else if (age >= 8 && age <= 17 && dto.doc_type != "TI")
                    context.AddFailure("doc_type", "Solo se permite Tarjeta Identidad (TI) para edades entre 8 - 17 años.");
                else if (age >= 18 && dto.doc_type != "CC")
                    context.AddFailure("doc_type", "Solo se permite Cédula de Ciudadanía (CC) para edades mayor o igual a 18 años.");
            });
        }
    }
}
