using BEXPrueba.Application.DTOs.City;
using BEXPrueba.Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Validators.City
{
    public class UpdateCityDTOValidator : AbstractValidator<UpdateCityDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCityDTOValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre de la ciudad es obligatorio")
                .MaximumLength(100).WithMessage("El nombre de la ciudad no puede superar los 100 caracteres");

            RuleFor(x => x.StateId)
                .NotEmpty().WithMessage("El ID del departamento es obligatorio")
                .MustAsync(StateExists).WithMessage("El departamento no existe");
        }

        private async Task<bool> StateExists(Guid stateId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Countries.ExistsAsync(stateId, cancellationToken);
        }
    }
}
