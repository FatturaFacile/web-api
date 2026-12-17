// <copyright file="ImplementEngineeringChangeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Releases the revision of an approved change from its effective date.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="access">The approval roles.</param>
/// <param name="workflow">The change workflow.</param>
/// <param name="reviser">The revision copier.</param>
/// <param name="releaser">The releaser.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImplementEngineeringChangeCommandHandler(
    IRepository<BillOfMaterials> boms,
    ManufacturingApprovalAccess access,
    EngineeringChangeWorkflow workflow,
    BomReviser reviser,
    BomReleaser releaser,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ImplementEngineeringChangeCommand, EngineeringChangeDto>
{
    /// <inheritdoc/>
    public Task<EngineeringChangeDto> Handle(ImplementEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EngineeringChangeDto> HandleCoreAsync(ImplementEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var change = await workflow.RequireAsync(request.Id, ManufacturingEngineeringChange.Approved, cancellationToken).ConfigureAwait(false);
        var proposal = change.ResultingBomId is { } proposalId
            ? await boms.GetByIdAsync(proposalId, cancellationToken).ConfigureAwait(false)
            : null;
        BillOfMaterials draft;
        if (proposal is not null && string.Equals(proposal.Status, ManufacturingVocabulary.PendingEcoApproval, StringComparison.Ordinal))
        {
            // The revision was prepared when the change was opened.
            draft = proposal;
            draft.Status = ManufacturingVocabulary.Draft;
            draft.EffectiveFrom = change.EffectiveDate;
        }
        else
        {
            var source = await boms.GetByIdAsync(change.BomId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
            var payload = JsonSerializer.Deserialize<EngineeringChangePayload>(change.ChangePayload)!;
            draft = await reviser.ReviseAsync(
                source,
                payload.NewRevision,
                $"Engineering change {change.EcoNumber}: {change.Title}",
                change.EffectiveDate,
                [.. payload.Components.Select(c => c.ToInput())],
                cancellationToken).ConfigureAwait(false);
        }

        draft.EngineeringChangeOrderId = change.Id;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await releaser.ReleaseAsync(draft, change.ApprovedBy ?? currentUser.UserId, cancellationToken).ConfigureAwait(false);
        change.Status = ManufacturingEngineeringChange.Implemented;
        change.ImplementedAt = clock.UtcNow;
        change.ResultingBomId = draft.Id;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return workflow.Describe(change);
    }
}
