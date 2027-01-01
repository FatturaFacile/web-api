// <copyright file="MergeCrmDuplicateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="MergeCrmDuplicateCommand"/>.</summary>
/// <param name="candidates">The candidates.</param>
/// <param name="leads">The leads.</param>
/// <param name="merger">The merger.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="audit">The audit.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MergeCrmDuplicateCommandHandler(
    IRepository<CrmLeadDuplicateCandidate> candidates,
    IRepository<CrmLead> leads,
    CrmLeadMerger merger,
    CrmLeadScorer scorer,
    CrmLeadAudit audit,
    CrmLeadPresenter presenter,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MergeCrmDuplicateCommand, CrmDuplicateMergeDto>
{
    /// <inheritdoc/>
    public Task<CrmDuplicateMergeDto> Handle(MergeCrmDuplicateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmDuplicateMergeDto> HandleCoreAsync(MergeCrmDuplicateCommand request, CancellationToken cancellationToken)
    {
        var candidate = await candidates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadDuplicateCandidate), request.Id);
        if (!string.Equals(candidate.Status, "pending", StringComparison.Ordinal))
        {
            throw new ConflictException("crm_duplicate_resolved", "The duplicate has already been resolved.");
        }

        if (candidate.CandidateLeadId is not { } otherId)
        {
            throw new FieldRuleViolationException("crm_duplicate_not_mergeable", "survivor", "Only two leads can be merged: convert the lead onto the existing record instead.");
        }

        var lead = await leads.GetByIdAsync(candidate.LeadId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), candidate.LeadId);
        var other = await leads.GetByIdAsync(otherId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), otherId);
        var keepOther = string.Equals(request.Survivor, "candidate", StringComparison.Ordinal);
        var (keep, drop) = keepOther ? (other, lead) : (lead, other);
        var choices = request.FieldChoices ?? ReadOnlyDictionary<string, string>.Empty;
        var fromDrop = choices.Where(c => !string.Equals(c.Value, request.Survivor, StringComparison.Ordinal)).Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var fromKeep = choices.Where(c => string.Equals(c.Value, request.Survivor, StringComparison.Ordinal)).Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        await merger.MergeAsync(keep, drop, fromDrop, fromKeep, cancellationToken).ConfigureAwait(false);
        candidate.Status = "merged";
        candidate.ResolvedBy = references.ActorId;
        candidate.ResolvedAt = clock.UtcNow;
        candidates.Update(candidate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await scorer.ApplyAsync(keep, cancellationToken).ConfigureAwait(false);
        leads.Update(keep);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["merged_lead_id"] = drop.Id.ToString(), ["duplicate_id"] = candidate.Id.ToString() };
        await audit.RecordAsync("LEAD_MERGED", nameof(CrmLead), keep.Id, details, cancellationToken).ConfigureAwait(false);
        var answer = (await presenter.PresentAsync([keep], cancellationToken).ConfigureAwait(false))[0];
        return new CrmDuplicateMergeDto(candidate.Id, candidate.Status, answer, drop.Id);
    }
}
