// <copyright file="EngineeringChangeWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.BomEngineering;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Opens, describes and moves engineering changes.</summary>
/// <param name="changes">The changes.</param>
/// <param name="reviser">The revision copier.</param>
/// <param name="differ">The comparison.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EngineeringChangeWorkflow(
    IRepository<ManufacturingEngineeringChange> changes,
    BomReviser reviser,
    BomDiffer differ,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    /// <summary>Copies a released revision into a proposal and submits its change.</summary>
    /// <param name="source">The released revision.</param>
    /// <param name="proposal">The requested revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposed revision and the change.</returns>
    public Task<(BillOfMaterials Bom, ManufacturingEngineeringChange Change)> ProposeAsync(BillOfMaterials source, RevisionProposal proposal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(proposal);
        return ProposeCoreAsync(source, proposal, cancellationToken);
    }

    /// <summary>Creates a change and saves it.</summary>
    /// <param name="change">The change; number and requester are filled in.</param>
    /// <param name="payload">The requested changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The change.</returns>
    public Task<ManufacturingEngineeringChange> OpenAsync(ManufacturingEngineeringChange change, EngineeringChangePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(change);
        ArgumentNullException.ThrowIfNull(payload);
        return OpenCoreAsync(change, payload, cancellationToken);
    }

    /// <summary>Reads a change that must be in a status.</summary>
    /// <param name="id">The change.</param>
    /// <param name="expected">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked change.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The change does not exist.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The change is in another status.</exception>
    public async Task<ManufacturingEngineeringChange> RequireAsync(Guid id, string expected, CancellationToken cancellationToken)
    {
        var change = await changes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BomEngineeringErrors.ChangeNotFound();
        return string.Equals(change.Status, expected, StringComparison.Ordinal)
            ? change
            : throw BomEngineeringErrors.ChangeStatus(change.EcoNumber, change.Status, expected);
    }

    /// <summary>Submits a draft change.</summary>
    /// <param name="change">The tracked change.</param>
    public void Submit(ManufacturingEngineeringChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        change.Status = ManufacturingEngineeringChange.Submitted;
        change.SubmittedAt = clock.UtcNow;
    }

    /// <summary>Describes a change.</summary>
    /// <param name="change">The change.</param>
    /// <returns>The description.</returns>
    public EngineeringChangeDto Describe(ManufacturingEngineeringChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        return mapper.Map<EngineeringChangeDto>(change) with
        {
            ChangePayload = JsonSerializer.Deserialize<EngineeringChangePayload>(change.ChangePayload),
            DiffPayload = change.DiffPayload is null ? null : JsonSerializer.Deserialize<BomRevisionDiffDto>(change.DiffPayload),
        };
    }

    private async Task<ManufacturingEngineeringChange> OpenCoreAsync(ManufacturingEngineeringChange change, EngineeringChangePayload payload, CancellationToken cancellationToken)
    {
        change.EcoNumber = ProductionAmounts.Number("ECO", clock.UtcNow);
        change.RequestedBy = currentUser.UserId;
        change.ChangePayload = JsonSerializer.Serialize(payload);
        await changes.AddAsync(change, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return change;
    }

    private async Task<(BillOfMaterials Bom, ManufacturingEngineeringChange Change)> ProposeCoreAsync(BillOfMaterials source, RevisionProposal proposal, CancellationToken cancellationToken)
    {
        var draft = await reviser.ReviseAsync(source, proposal.NewRevision, proposal.Reason, proposal.EffectiveFrom, proposal.Changes, cancellationToken).ConfigureAwait(false);
        var diff = await differ.CompareAsync(source, draft, cancellationToken).ConfigureAwait(false);
        var change = new ManufacturingEngineeringChange
        {
            Title = proposal.Title ?? $"Revision {draft.Revision} of {source.BomNumber}",
            Reason = proposal.Reason,
            BomId = source.Id,
            ResultingBomId = draft.Id,
            EffectiveDate = proposal.EffectiveFrom ?? DateOnly.FromDateTime(clock.UtcNow),
            DiffPayload = JsonSerializer.Serialize(diff),
        };
        Submit(change);
        draft.EngineeringChangeOrderId = change.Id;
        draft.Status = ManufacturingVocabulary.PendingEcoApproval;
        var payload = new EngineeringChangePayload(draft.Revision, [.. proposal.Changes.Select(EngineeringComponentChange.From)], draft.Id);
        _ = await OpenCoreAsync(change, payload, cancellationToken).ConfigureAwait(false);
        return (draft, change);
    }
}
