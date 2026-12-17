// <copyright file="BomReleaser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Releases a draft revision and ends the validity of the previous one the day before.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="items">The items.</param>
/// <param name="exploder">The exploder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BomReleaser(
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingItem> items,
    BomExploder exploder,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Releases and saves the revision.</summary>
    /// <param name="bom">The tracked draft.</param>
    /// <param name="approverId">The approver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task ReleaseAsync(BillOfMaterials bom, Guid? approverId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bom);
        return ReleaseCoreAsync(bom, approverId, cancellationToken);
    }

    private async Task ReleaseCoreAsync(BillOfMaterials bom, Guid? approverId, CancellationToken cancellationToken)
    {
        var lines = await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            throw MasterDataErrors.BomWithoutComponents();
        }

        var item = await items.GetByIdAsync(bom.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var from = bom.EffectiveFrom ?? today;
        _ = await exploder.ExplodeAsync(bom, 1m, from, cancellationToken).ConfigureAwait(false);
        var others = await boms.ListAsync(
            b => b.ItemId == bom.ItemId && b.Id != bom.Id && (b.Status == ManufacturingVocabulary.Active || b.Status == ManufacturingVocabulary.Superseded),
            cancellationToken).ConfigureAwait(false);
        foreach (var other in others.Where(o => o.EffectiveTo is null || o.EffectiveTo >= from))
        {
            if (other.EffectiveFrom >= from)
            {
                throw MasterDataErrors.BomLaterEffective(other.BomNumber, other.Revision);
            }

            other.EffectiveTo = from.AddDays(-1);
            other.Status = ManufacturingVocabulary.Superseded;
            boms.Update(other);
        }

        bom.Status = ManufacturingVocabulary.Active;
        bom.EffectiveFrom = from;
        bom.ApprovedBy = approverId;
        bom.ApprovedAt = clock.UtcNow;
        if (from <= today || item.DefaultBomId is null)
        {
            item.DefaultBomId = bom.Id;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
