// <copyright file="GetBomDiffQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>Compares bills of materials.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="boms">The bills.</param>
/// <param name="flattener">The flattener.</param>
public sealed class GetBomDiffQueryHandler(IRepository<ItemRevision> revisions, IRepository<BillOfMaterials> boms, BomFlattener flattener)
    : IRequestHandler<GetBomDiffQuery, BomDiffDto>
{
    /// <inheritdoc/>
    public Task<BomDiffDto> Handle(GetBomDiffQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Label(BillOfMaterials bom) => $"{bom.BomNumber} ({bom.Revision})";

    private async Task<BomDiffDto> HandleCoreAsync(GetBomDiffQuery request, CancellationToken cancellationToken)
    {
        if (Guid.TryParse(request.RevisionId, out var single))
        {
            var revision = await revisions.GetByIdAsync(single, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
            var manufacturing = revision.MbomId is { } mbomId ? await boms.GetByIdAsync(mbomId, cancellationToken).ConfigureAwait(false) : null;
            var before = manufacturing is null ? [] : await flattener.FlattenAsync(manufacturing, cancellationToken).ConfigureAwait(false);
            var after = await flattener.FlattenPartsAsync(PlmJson.Read(revision.EbomStructureJson), cancellationToken).ConfigureAwait(false);
            return BomComparison.Compare(before, after) with
            {
                FromBomId = manufacturing?.Id,
                FromLabel = manufacturing is null ? "mBOM -" : "mBOM " + Label(manufacturing),
                ToLabel = "eBOM (CAD)",
            };
        }

        Guid? fromId = Guid.TryParse(request.FromBomId, out var from) ? from : null;
        Guid? toId = Guid.TryParse(request.ToBomId, out var to) ? to : null;
        if (Guid.TryParse(request.FromRevisionId, out var fromRevision) && Guid.TryParse(request.ToRevisionId, out var toRevision))
        {
            fromId = (await revisions.GetByIdAsync(fromRevision, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound()).MbomId;
            toId = (await revisions.GetByIdAsync(toRevision, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound()).MbomId;
        }

        if (fromId is not { } older || toId is not { } newer)
        {
            throw PlmErrors.BomsRequired();
        }

        var fromBom = await boms.GetByIdAsync(older, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var toBom = await boms.GetByIdAsync(newer, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var comparison = BomComparison.Compare(
            await flattener.FlattenAsync(fromBom, cancellationToken).ConfigureAwait(false),
            await flattener.FlattenAsync(toBom, cancellationToken).ConfigureAwait(false));
        return comparison with { FromBomId = fromBom.Id, ToBomId = toBom.Id, FromLabel = Label(fromBom), ToLabel = Label(toBom) };
    }
}
