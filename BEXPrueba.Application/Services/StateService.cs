using AutoMapper;
using BEXPrueba.Application.DTOs.State;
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
    public class StateService : IStateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateStateDTO> _createValidator;
        private readonly IValidator<UpdateStateDTO> _updateValidator;

        public StateService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<CreateStateDTO> createValidator,
            IValidator<UpdateStateDTO> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<IEnumerable<StateDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var states = await _unitOfWork.States.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<StateDTO>>(states);
        }

        public async Task<StateDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var state = await _unitOfWork.States.GetByIdAsync(id, cancellationToken);
            return state == null ? null : _mapper.Map<StateDTO>(state);
        }

        public async Task<IEnumerable<StateDTO>> GetByCountryIdAsync(Guid countryId, CancellationToken cancellationToken = default)
        {
            var states = await _unitOfWork.States.GetByCountryIdAsync(countryId, cancellationToken);
            return _mapper.Map<IEnumerable<StateDTO>>(states);
        }

        public async Task<StateDTO> CreateAsync(CreateStateDTO dto, CancellationToken cancellationToken = default)
        {
            var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var state = State.Create(dto.Name, dto.CountryId);

            await _unitOfWork.States.AddAsync(state, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            state = await _unitOfWork.States.GetByIdAsync(state.Id, cancellationToken);
            return _mapper.Map<StateDTO>(state!);
        }

        public async Task<StateDTO> UpdateAsync(Guid id, UpdateStateDTO dto, CancellationToken cancellationToken = default)
        {
            var validationResult = await _updateValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var state = await _unitOfWork.States.GetByIdAsync(id, cancellationToken);
            if (state == null)
                throw new NotFoundException($"El departamento con el id {id} no existe");
            
            state.Update(dto.Name, dto.CountryId);

            await _unitOfWork.States.UpdateAsync(state, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            state = await _unitOfWork.States.GetByIdAsync(id, cancellationToken);
            return _mapper.Map<StateDTO>(state!);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var state = await _unitOfWork.States.GetByIdAsync(id, cancellationToken);
            if (state == null)
                throw new NotFoundException($"El departamento con el id {id} no existe");

            await _unitOfWork.States.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
