// <copyright file="UpdateCartonTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Handles <see cref="UpdateCartonTypeCommand"/> (Laravel "CartonTypeController::update").
/// </summary>
/// <param name="cartons">The carton types.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCartonTypeCommandHandler(IRepository<CartonType> cartons, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCartonTypeCommand, CartonTypeDto>
{
    /// <inheritdoc/>
    public Task<CartonTypeDto> Handle(UpdateCartonTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CartonTypeDto> HandleCoreAsync(UpdateCartonTypeCommand command, CancellationToken cancellationToken)
    {
        var carton = await cartons.GetByIdAsync(command.CartonTypeId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.CartonTypeNotFound();
        var tare = command.TareWeightKg.Value ?? carton.TareWeightKg;
        var max = command.MaxWeightKg.HasValue ? command.MaxWeightKg.Value : carton.MaxWeightKg;
        if (max is { } ceiling && ceiling <= tare)
        {
            throw WmsErrors.CartonMaxBelowTare();
        }

        carton.Change(
            command.Code.Value ?? carton.Code,
            command.Name.Value ?? carton.Name,
            (command.LengthCm.Value ?? carton.LengthCm, command.WidthCm.Value ?? carton.WidthCm, command.HeightCm.Value ?? carton.HeightCm),
            (tare, max),
            command.UnitCost.HasValue ? command.UnitCost.Value : carton.UnitCost,
            command.IsActive.Value ?? carton.IsActive);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CartonTypePresenter.Present(carton);
    }
}
