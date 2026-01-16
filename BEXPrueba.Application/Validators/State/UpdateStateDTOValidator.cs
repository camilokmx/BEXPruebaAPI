using BEXPrueba.Application.DTOs.State;
using BEXPrueba.Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Validators.State
{
    public class UpdateStateDTOValidator : AbstractValidator<UpdateStateDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStateDTOValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Name)
                 .NotEmpty().WithMessage("El nombre del departamento es obligatorio")
                 .MaximumLength(100).WithMessage("El nombre del departamento no puede superar los 100 caracteres");

            RuleFor(x => x.CountryId)
                .NotEmpty().WithMessage("El ID del país es obligatorio")
                .MustAsync(CountryExists).WithMessage("El país no existe");
        }

        private async Task<bool> CountryExists(Guid countryId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Countries.ExistsAsync(countryId, cancellationToken);
        }
    }
}
