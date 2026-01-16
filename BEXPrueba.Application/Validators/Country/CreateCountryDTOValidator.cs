using BEXPrueba.Application.DTOs.Country;
using BEXPrueba.Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Validators.Country
{
    public class CreateCountryDTOValidator : AbstractValidator<CreateCountryDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCountryDTOValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Name)
                 .NotEmpty().WithMessage("El nombre del país es obligatorio")
                 .MaximumLength(100).WithMessage("El nombre del país no puede superar los 100 caracteres");

            RuleFor(x => x.IsoCode)
                .NotEmpty().WithMessage("El código del país es obligatorio")
                .Length(2).WithMessage("El código del país debe tener exactamente 2 caracteres")
                .Matches("^[A-Z]{2}$").WithMessage("El código del país debe contener 2 letras mayúsculas")
                .MustAsync(BeUniqueCode).WithMessage("El código del país ya existe");

        }

        private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
        {
            return !await _unitOfWork.Countries.IsoCodeExistsAsync(code, null, cancellationToken);
        }
    }
}
