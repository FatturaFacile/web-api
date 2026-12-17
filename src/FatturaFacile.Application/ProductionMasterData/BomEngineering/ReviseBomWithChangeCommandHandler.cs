// <copyright file="ReviseBomWithChangeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Creates a draft, or proposes a revision and submits its engineering change.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="creator">The draft creator.</param>
/// <param name="workflow">The change workflow.</param>
/// <param name="reader">The revision reader.</param>
public sealed class ReviseBomWithChangeCommandHandler(IRepository<BillOfMaterials> boms, BomCreator creator, EngineeringChangeWorkflow workflow, BomReader reader)
    : IRequestHandler<ReviseBomWithChangeCommand, BomRevisionResultDto>
{
    /// <inheritdoc/>
    public Task<BomRevisionResultDto> Handle(ReviseBomWithChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomRevisionResultDto> HandleCoreAsync(ReviseBomWithChangeCommand request, CancellationToken cancellationToken)
    {
        if (request.SourceBomId.Value is not { } sourceId)
        {
            var created = await creator.CreateAsync(request, cancellationToken).ConfigureAwait(false);
            return new(await reader.DescribeAsync(created, cancellationToken).ConfigureAwait(false), EngineeringChange: null);
        }

        var source = await boms.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        if (source.IsLocked)
        {
            throw MasterDataErrors.BomLocked();
        }

        if (!string.Equals(source.Status, ManufacturingVocabulary.Active, StringComparison.Ordinal))
        {
            throw BomEngineeringErrors.NotReleased(source.BomNumber, source.Revision);
        }

        var (proposal, change) = await workflow.ProposeAsync(
            source,
            new RevisionProposal(
                request.Reason.Value!,
                request.Title.Value,
                request.NewRevision.Value,
                request.EffectiveFrom.Value,
                request.Components.Value ?? []),
            cancellationToken).ConfigureAwait(false);
        return new(await reader.DescribeAsync(proposal, cancellationToken).ConfigureAwait(false), workflow.Describe(change));
    }
}
