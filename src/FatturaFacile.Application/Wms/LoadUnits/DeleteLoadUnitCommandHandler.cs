// <copyright file="DeleteLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="DeleteLoadUnitCommand"/> (Laravel "LoadUnitService::delete"): only a unit that holds no goods and no nested unit and
/// is not staged or shipped can be deleted.
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="lines">The item lines of the load units.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLoadUnitCommandHandler(IRepository<LoadUnit> units, IRepository<LoadUnitItem> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLoadUnitCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await units.GetByIdAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.LoadUnitNotFound();
        var id = unit.Id;
        if (string.Equals(unit.Status, WmsLoadUnitStatuses.Staged, StringComparison.Ordinal)
            || string.Equals(unit.Status, WmsLoadUnitStatuses.Shipped, StringComparison.Ordinal)
            || await lines.AnyAsync(l => l.LoadUnitId == id, cancellationToken).ConfigureAwait(false)
            || await units.AnyAsync(u => u.ParentLoadUnitId == id, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.LoadUnitNotEmpty();
        }

        units.Remove(unit);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
