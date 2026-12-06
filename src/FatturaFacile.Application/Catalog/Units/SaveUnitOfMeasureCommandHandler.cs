// <copyright file="SaveUnitOfMeasureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.Units;

/// <summary>
/// Handles <see cref="SaveUnitOfMeasureCommand"/>; changing a shared unit is rejected by the tenant guard of the unit
/// of work.
/// </summary>
/// <param name="units">The unit repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveUnitOfMeasureCommandHandler(IRepository<UnitOfMeasure> units, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveUnitOfMeasureCommand, UnitOfMeasureDto>
{
    /// <inheritdoc/>
    public Task<UnitOfMeasureDto> Handle(SaveUnitOfMeasureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UnitOfMeasureDto> HandleCoreAsync(SaveUnitOfMeasureCommand command, CancellationToken cancellationToken)
    {
        UnitOfMeasure unit;
        if (command.Id is { } id)
        {
            unit = await units.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(UnitOfMeasure), id);
            if (command.Code.HasValue)
            {
                unit.Recode(command.Code.Value!);
            }

            if (command.Name.HasValue)
            {
                unit.Rename(command.Name.Value!);
            }
        }
        else
        {
            unit = new UnitOfMeasure(command.Code.Value!, command.Name.Value!);
            await units.AddAsync(unit, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<UnitOfMeasureDto>(unit);
    }
}
