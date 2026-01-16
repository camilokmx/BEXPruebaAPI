using AutoMapper;
using BEXPrueba.Application.DTOs.Country;
using BEXPrueba.Application.Exceptions;
using BEXPrueba.Application.Services.Contracts;
using BEXPrueba.Domain.Entities;
using BEXPrueba.Domain.Exceptions;
using BEXPrueba.Domain.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Services
{
    public class CountryService : ICountryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateCountryDTO> _createValidator;
        private readonly IValidator<UpdateCountryDTO> _updateValidator;

        public CountryService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateCountryDTO> createValidator,
            IValidator<UpdateCountryDTO> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<IEnumerable<CountryDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var countries = await _unitOfWork.Countries.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<CountryDTO>>(countries);
        }

        public async Task<CountryDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var country = await _unitOfWork.Countries.GetByIdAsync(id, cancellationToken);
            return country == null ? null : _mapper.Map<CountryDTO>(country);
        }

        public async Task<CountryDTO> CreateAsync(CreateCountryDTO dto, CancellationToken cancellationToken = default)
        {
            var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);
            
            var country = Country.Create(dto.Name, dto.IsoCode);

            await _unitOfWork.Countries.AddAsync(country, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CountryDTO>(country);
        }

        public async Task<CountryDTO> UpdateAsync(Guid id, UpdateCountryDTO dto, CancellationToken cancellationToken = default)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var country = await _unitOfWork.Countries.GetByIdAsync(id, cancellationToken);
            if (country == null)
                throw new Domain.Exceptions.NotFoundException($"No se econtró el país con el id {id}");


            if (country.IsoCode != dto.IsoCode)
            {
                var codeExists = await _unitOfWork.Countries.IsoCodeExistsAsync(dto.IsoCode, id, cancellationToken);
                if (codeExists)
                    throw new BusinessRuleException("El código iso del país ya existe");
            }

            country.Update(dto.Name, dto.IsoCode);
                        
            await _unitOfWork.Countries.UpdateAsync(country, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CountryDTO>(country);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var country = await _unitOfWork.Countries.GetByIdAsync(id, cancellationToken);
            if (country == null)
                throw new Domain.Exceptions.NotFoundException($"El país con el id {id} no existe");

            await _unitOfWork.Countries.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
