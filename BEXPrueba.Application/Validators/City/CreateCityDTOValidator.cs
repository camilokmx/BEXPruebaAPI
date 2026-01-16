using BEXPrueba.Application.DTOs.City;
using BEXPrueba.Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Validators.City
{
    public class CreateCityDTOValidator : AbstractValidator<CreateCityDTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCityDTOValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre de la ciudad es obligatorio")
                .MaximumLength(100).WithMessage("El nombre de la ciudad no puede superar los 100 caracteres");

            RuleFor(x => x.StateId)
                .NotEmpty().WithMessage("El ID de departamento es obligatorio")
                .MustAsync(StateExists).WithMessage("El departamento no existe");

            RuleFor(x => x)
                .MustAsync(BeUniqueNameInState)
                .WithMessage("El nombre de la ciudad ya existe en este departamento")
                .WithName("Name");
        }

        private async Task<bool> StateExists(Guid stateId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.States.ExistsAsync(stateId, cancellationToken);
        }

        private async Task<bool> BeUniqueNameInState(CreateCityDTO dto, CancellationToken cancellationToken)
        {
            return !await _unitOfWork.Cities.NameExistsInStateAsync(dto.Name, dto.StateId, null, cancellationToken);
        }
    }
}
