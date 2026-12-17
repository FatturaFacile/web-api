// <copyright file="BomReviser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Copies a revision, with component changes and co-products, into a new draft.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="coProducts">The secondary outputs.</param>
/// <param name="exploder">The line reader.</param>
/// <param name="writer">The line writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BomReviser(
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingBomCoProduct> coProducts,
    BomExploder exploder,
    BomWriter writer,
    IUnitOfWork unitOfWork)
{
    private const int MaxNotes = 5000;

    /// <summary>Creates and saves the draft.</summary>
    /// <param name="source">The copied revision.</param>
    /// <param name="newRevision">The requested label, or <see langword="null"/> for the next one.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="effectiveFrom">The first day of validity.</param>
    /// <param name="changes">The component changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    public Task<BillOfMaterials> ReviseAsync(
        BillOfMaterials source,
        string? newRevision,
        string? reason,
        DateOnly? effectiveFrom,
        IReadOnlyList<BomComponentInput> changes,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(changes);
        return ReviseCoreAsync(source, (newRevision, reason, effectiveFrom), changes, cancellationToken);
    }

    private async Task<BillOfMaterials> ReviseCoreAsync(
        BillOfMaterials source,
        (string? NewRevision, string? Reason, DateOnly? EffectiveFrom) header,
        IReadOnlyList<BomComponentInput> changes,
        CancellationToken cancellationToken)
    {
        var revision = header.NewRevision ?? BomRevisionLabel.After(source.Revision, source.Version);
        if (await boms.AnyAsync(b => b.BomNumber == source.BomNumber && b.Revision == revision, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.BomRevisionExists("new_revision", source.BomNumber, revision);
        }

        var current = await exploder.ListLinesAsync(source.Id, cancellationToken).ConfigureAwait(false);
        var lines = BomLineChanges.Apply(current, changes);
        var notes = $"Revision {revision} of {source.Revision}: {header.Reason}";
        var draft = new BillOfMaterials
        {
            BomNumber = source.BomNumber,
            ItemId = source.ItemId,
            Name = source.Name,
            Revision = revision,
            Version = await writer.NextVersionAsync(source.BomNumber, cancellationToken).ConfigureAwait(false),
            BomType = source.BomType,
            BaseQuantity = source.BaseQuantity,
            Uom = source.Uom,
            EffectiveFrom = header.EffectiveFrom,
            SupersedesBomId = source.Id,
            Notes = notes.Length > MaxNotes ? notes[..MaxNotes] : notes,
        };
        await boms.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        await writer.AddLinesAsync(draft, lines, cancellationToken).ConfigureAwait(false);
        var sourceId = source.Id;
        foreach (var output in await coProducts.ListAsync(c => c.BomId == sourceId, cancellationToken).ConfigureAwait(false))
        {
            await coProducts.AddAsync(
                new ManufacturingBomCoProduct
                {
                    BomId = draft.Id,
                    ProductItemId = output.ProductItemId,
                    ProductType = output.ProductType,
                    OutputRatioQty = output.OutputRatioQty,
                    CostAllocationPercentage = output.CostAllocationPercentage,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return draft;
    }
}
