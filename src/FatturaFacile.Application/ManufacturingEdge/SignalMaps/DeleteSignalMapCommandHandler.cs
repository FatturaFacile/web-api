// <copyright file="DeleteSignalMapCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Deletes a signal mapping.</summary>
/// <param name="maps">The mappings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSignalMapCommandHandler(IRepository<ManufacturingMachineSignalMap> maps, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSignalMapCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSignalMapCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSignalMapCommand request, CancellationToken cancellationToken)
    {
        var map = await maps.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EdgeErrors.SignalMapNotFound();
        maps.Remove(map);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
