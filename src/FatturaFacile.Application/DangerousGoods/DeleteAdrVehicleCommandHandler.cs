// <copyright file="DeleteAdrVehicleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Deletes a vehicle profile.</summary>
/// <param name="vehicles">The vehicles dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class DeleteAdrVehicleCommandHandler(
    IRepository<AdrVehicleProfile> vehicles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAdrVehicleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteAdrVehicleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteAdrVehicleCommand request, CancellationToken cancellationToken)
    {
        vehicles.Remove(await vehicles.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_vehicle_not_found"));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
