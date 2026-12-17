// <copyright file="MassReplaceComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Proposes one revision and engineering change for every released BOM that uses the component.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="items">The items.</param>
/// <param name="access">The approval roles.</param>
/// <param name="exploder">The line reader.</param>
/// <param name="workflow">The change workflow.</param>
public sealed class MassReplaceComponentCommandHandler(
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingItem> items,
    ManufacturingApprovalAccess access,
    BomExploder exploder,
    EngineeringChangeWorkflow workflow) : IRequestHandler<MassReplaceComponentCommand, MassReplaceResultDto>
{
    /// <inheritdoc/>
    public Task<MassReplaceResultDto> Handle(MassReplaceComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BomComponentInput[] Swap(BillOfMaterialsComponent line, Guid obsolete, Guid substitute) =>
    [
        new() { Action = new("remove"), ComponentItemId = new(obsolete) },
        new()
        {
            Action = new("add"),
            ComponentItemId = new(substitute),
            Sequence = new(line.Sequence),
            QuantityPer = new(line.QuantityPer),
            ScrapPercentage = new(line.ScrapPercentage),
            YieldPercentage = new(line.YieldPercentage),
            FixedScrapQuantity = new(line.FixedScrapQuantity),
            IsPhantom = new(line.IsPhantom),
            IssueMethod = new(line.IssueMethod),
            OperationSequence = new(line.OperationSequence),
            SubstituteItemIds = new Messaging.Optional<IReadOnlyList<string>?>([.. line.SubstituteItemIds.Where(id => id != substitute).Select(id => id.ToString())]),
            Notes = new(line.Notes),
        },
    ];

    private async Task<MassReplaceResultDto> HandleCoreAsync(MassReplaceComponentCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var obsolete = await items.GetByIdAsync(request.ObsoleteItemId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var substitute = await items.GetByIdAsync(request.SubstituteItemId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        if (!string.Equals(obsolete.Uom, substitute.Uom, StringComparison.Ordinal))
        {
            throw BomEngineeringErrors.ReplacementUnit(substitute.ItemCode, obsolete.ItemCode);
        }

        var dryRun = request.DryRun.Value ?? false;
        var released = await boms.ListAsync(b => b.Status == ManufacturingVocabulary.Active, cancellationToken).ConfigureAwait(false);
        var replaced = new List<MassReplacedBomDto>();
        var skipped = new List<MassReplaceSkippedDto>();
        foreach (var bom in released.OrderBy(b => b.BomNumber, StringComparer.Ordinal))
        {
            var lines = await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false);
            if (lines.FirstOrDefault(l => l.ComponentItemId == obsolete.Id) is not { } line)
            {
                continue;
            }

            if (bom.IsLocked)
            {
                skipped.Add(new(bom.Id, bom.BomNumber, "locked"));
            }
            else if (lines.Any(l => l.ComponentItemId == substitute.Id))
            {
                skipped.Add(new(bom.Id, bom.BomNumber, "already_contains_substitute"));
            }
            else if (bom.ItemId == substitute.Id)
            {
                skipped.Add(new(bom.Id, bom.BomNumber, "substitute_is_the_product"));
            }
            else if (dryRun)
            {
                replaced.Add(new(bom.Id, bom.BomNumber, bom.Revision, NewBomId: null, NewRevision: null, EcoId: null, EcoNumber: null));
            }
            else
            {
                var proposal = new RevisionProposal(
                    request.Reason.Value!,
                    $"Replace {obsolete.ItemCode} with {substitute.ItemCode} in {bom.BomNumber}",
                    NewRevision: null,
                    request.EffectiveFrom.Value,
                    Swap(line, obsolete.Id, substitute.Id));
                var (draft, change) = await workflow.ProposeAsync(bom, proposal, cancellationToken).ConfigureAwait(false);
                replaced.Add(new(bom.Id, bom.BomNumber, bom.Revision, draft.Id, draft.Revision, change.Id, change.EcoNumber));
            }
        }

        return new(obsolete.Id, substitute.Id, dryRun, replaced, skipped);
    }
}
