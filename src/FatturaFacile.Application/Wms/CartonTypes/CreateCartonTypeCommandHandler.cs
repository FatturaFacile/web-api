// <copyright file="CreateCartonTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Handles <see cref="CreateCartonTypeCommand"/> (Laravel "CartonTypeController::store").
/// </summary>
/// <param name="cartons">The carton types.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCartonTypeCommandHandler(IRepository<CartonType> cartons, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCartonTypeCommand, CartonTypeDto>
{
    /// <inheritdoc/>
    public Task<CartonTypeDto> Handle(CreateCartonTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CartonTypeDto> HandleCoreAsync(CreateCartonTypeCommand command, CancellationToken cancellationToken)
    {
        var tare = command.TareWeightKg.Value!.Value;
        if (command.MaxWeightKg.Value is { } max && max <= tare)
        {
            throw WmsErrors.CartonMaxBelowTare();
        }

        var carton = new CartonType(
            command.Code.Value!,
            command.Name.Value!,
            (command.LengthCm.Value!.Value, command.WidthCm.Value!.Value, command.HeightCm.Value!.Value),
            (tare, command.MaxWeightKg.Value),
            command.UnitCost.Value,
            command.IsActive.Value ?? true);
        carton.AssignTenant(tenants.TenantId);
        await cartons.AddAsync(carton, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CartonTypePresenter.Present(carton);
    }
}
