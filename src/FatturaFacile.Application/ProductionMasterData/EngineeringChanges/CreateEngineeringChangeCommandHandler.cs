// <copyright file="CreateEngineeringChangeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Creates a draft engineering change.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="workflow">The change workflow.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateEngineeringChangeCommandHandler(IRepository<BillOfMaterials> boms, EngineeringChangeWorkflow workflow, IDateTimeProvider clock)
    : IRequestHandler<CreateEngineeringChangeCommand, EngineeringChangeDto>
{
    /// <inheritdoc/>
    public Task<EngineeringChangeDto> Handle(CreateEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EngineeringChangeDto> HandleCoreAsync(CreateEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.BomId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        if (string.Equals(bom.Status, ManufacturingVocabulary.Draft, StringComparison.Ordinal))
        {
            throw BomEngineeringErrors.ChangeOnDraft();
        }

        var change = new ManufacturingEngineeringChange
        {
            Title = request.Title.Value!,
            Reason = request.Reason.Value!,
            Description = request.Description.Value,
            ChangeType = request.ChangeType.Value ?? "bom_change",
            BomId = bom.Id,
            EffectiveDate = request.EffectiveDate.Value ?? DateOnly.FromDateTime(clock.UtcNow),
        };
        var payload = new EngineeringChangePayload(
            request.NewRevision.Value,
            [.. request.Components.Value!.Select(EngineeringComponentChange.From)],
            ProposalBomId: null);
        return workflow.Describe(await workflow.OpenAsync(change, payload, cancellationToken).ConfigureAwait(false));
    }
}
