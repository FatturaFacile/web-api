// <copyright file="MergeLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Moves the content and the nested units of the source into the target and consumes the source.
/// </summary>
/// <param name="scope">The unit scope.</param>
/// <param name="units">The load units.</param>
/// <param name="lines">The unit content.</param>
/// <param name="family">The nested units.</param>
public sealed class MergeLoadUnitCommandHandler(
    LoadUnitScope scope,
    IRepository<LoadUnit> units,
    IRepository<LoadUnitItem> lines,
    LoadUnitFamily family)
    : IRequestHandler<MergeLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc />
    public Task<LoadUnitDto> Handle(MergeLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(MergeLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var source = await scope.LoadEditableAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var target = await scope.LoadEditableAsync(command.TargetLoadUnitId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var members = await family.IdsAsync(source.Id, cancellationToken).ConfigureAwait(false);
        if (source.Id == target.Id || members.Contains(target.Id))
        {
            throw LoadUnitActionErrors.NestLoop();
        }

        if (source.BinId is null || source.BinId != target.BinId)
        {
            throw LoadUnitActionErrors.MergeSameBin();
        }

        var sourceId = source.Id;
        var targetId = target.Id;
        var children = await units.ListAsync(u => u.ParentLoadUnitId == sourceId, cancellationToken).ConfigureAwait(false);
        if (children.Count > 0 && !WmsContainerTypes.IsCarrier(target.ContainerType))
        {
            throw LoadUnitActionErrors.ParentNotCarrier(target.ContainerType);
        }

        var existing = await lines.ListAsync(l => l.LoadUnitId == targetId, cancellationToken).ConfigureAwait(false);
        foreach (var line in await lines.ListAsync(l => l.LoadUnitId == sourceId, cancellationToken).ConfigureAwait(false))
        {
            var match = existing.FirstOrDefault(l => l.StockItemId == line.StockItemId && l.LotId == line.LotId);
            if (match is null)
            {
                line.MoveTo(targetId);
                lines.Update(line);
            }
            else
            {
                match.ChangeQuantity(match.Quantity + line.Quantity);
                lines.Update(match);
                lines.Remove(line);
            }
        }

        foreach (var child in children)
        {
            child.NestIn(targetId);
            units.Update(child);
        }

        source.Consume();
        units.Update(source);
        target.Open();
        await scope.SaveAsync(target, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(target, cancellationToken).ConfigureAwait(false);
    }
}
