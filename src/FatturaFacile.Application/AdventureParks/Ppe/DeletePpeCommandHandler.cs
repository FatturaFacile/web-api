// <copyright file="DeletePpeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="DeletePpeCommand"/>.
/// </summary>
/// <param name="lookup">Finds the item.</param>
/// <param name="assets">The items.</param>
/// <param name="usage">Tells whether the item is out.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePpeCommandHandler(PpeLookup lookup, IRepository<PpeAsset> assets, IPpeUsageChecker usage, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePpeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePpeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var asset = await lookup.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(asset.Status, PpeStatuses.InUse, StringComparison.Ordinal)
            || await usage.IsOutAsync(asset.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AdventureParksErrors.InUse(asset.SerialCode);
        }

        assets.Remove(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
