using BEXPrueba.Application.DTOs.Country;
using BEXPrueba.Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Validators.Country
{
    public class UpdateCountryDTOValidator : AbstractValidator<UpdateCountryDTO>
    {

        public UpdateCountryDTOValidator()
        {   
            RuleFor(x => x.Name)
                 .NotEmpty().WithMessage("El nombre del país es obligatorio")
                 .MaximumLength(100).WithMessage("El nombre del país no puede superar los 100 caracteres");

            RuleFor(x => x.IsoCode)
                .NotEmpty().WithMessage("El código del país es obligatorio")
                .Length(2).WithMessage("El código del país debe tener exactamente 2 caracteres")
                .Matches("^[A-Z]{2}$").WithMessage("El código del país debe contener 2 letras mayúsculas")                
                .WithMessage("El código del país ya existe");
        }

    }
}
