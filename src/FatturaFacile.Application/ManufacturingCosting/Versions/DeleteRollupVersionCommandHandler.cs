// <copyright file="DeleteRollupVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="DeleteRollupVersionCommand"/>.</summary>
/// <param name="store">The versions.</param>
/// <param name="versions">The repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRollupVersionCommandHandler(RollupVersionStore store, IRepository<StandardCostRollupVersion> versions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRollupVersionCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRollupVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRollupVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(version.Status, CostingContract.Simulated, StringComparison.Ordinal))
        {
            throw CostingErrors.VersionFrozen(version.Code);
        }

        versions.Remove(version);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
