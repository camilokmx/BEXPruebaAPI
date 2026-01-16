using AutoMapper;
using BEXPrueba.Application.DTOs.City;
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
    public class CityService : ICityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateCityDTO> _createValidator;
        private readonly IValidator<UpdateCityDTO> _updateValidator;

        public CityService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateCityDTO> createValidator,
            IValidator<UpdateCityDTO> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<IEnumerable<CityDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var cities = await _unitOfWork.Cities.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<CityDTO>>(cities);
        }

        public async Task<CityDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var city = await _unitOfWork.Cities.GetByIdAsync(id, cancellationToken);
            return city == null ? null : _mapper.Map<CityDTO>(city);
        }

        public async Task<IEnumerable<CityDTO>> GetByStateIdAsync(Guid stateId, CancellationToken cancellationToken = default)
        {
            var cities = await _unitOfWork.Cities.GetByStateIdAsync(stateId, cancellationToken);
            return _mapper.Map<IEnumerable<CityDTO>>(cities);
        }

        public async Task<CityDTO> CreateAsync(CreateCityDTO dto, CancellationToken cancellationToken = default)
        {
            var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var city = City.Create(dto.Name, dto.StateId);

            await _unitOfWork.Cities.AddAsync(city, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            city = await _unitOfWork.Cities.GetByIdAsync(city.Id, cancellationToken);
            return _mapper.Map<CityDTO>(city!);
        }

        public async Task<CityDTO> UpdateAsync(Guid id, UpdateCityDTO dto, CancellationToken cancellationToken = default)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var city = await _unitOfWork.Cities.GetByIdAsync(id, cancellationToken);
            if (city == null)
                throw new NotFoundException($"La ciudad con el {id} no existe");

            city.Update(dto.Name, dto.StateId);

            await _unitOfWork.Cities.UpdateAsync(city, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Recargar con State
            city = await _unitOfWork.Cities.GetByIdAsync(id, cancellationToken);
            return _mapper.Map<CityDTO>(city!);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var city = await _unitOfWork.Cities.GetByIdAsync(id, cancellationToken);
            if (city == null)
                throw new NotFoundException($"La ciudad con el {id} no existe");

            await _unitOfWork.Cities.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
